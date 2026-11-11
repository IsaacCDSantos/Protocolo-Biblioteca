using TMPro;
using UnityEngine;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Itens;
using ProtocoloBiblioteca.Transicao;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// PUZZLE 1 – CALIBRAÇÃO (banheiro). O espelho é um painel da BIA que mostra a CAM 02.
    /// A gravação tem diferenças em relação ao banheiro real; o jogador usa E nos objetos até
    /// ficar igual. Cada acerto reduz o chiado, cada erro aumenta. Calibrado, a imagem mostra a
    /// chave espelhada e o jogador abre o terminal da BIA com T.
    /// </summary>
    public class PuzzleCalibracao : MonoBehaviour
    {
        [Header("Fragmento")]
        public FragmentoBIA fragmento;

        [Header("Câmera")]
        [Min(1)] public int numeroCamera = 2;
        [Tooltip("Chiado somado por objeto diferente da gravação (3 diferenças x 0,28 = 0,84).")]
        [Range(0f, 1f)] public float chiadoPorDiferenca = 0.28f;

        [Header("Painel (espelho)")]
        public Transform painel;
        [Min(0.1f)] public float alcancePainel = 0.6f;
        public string rotuloPainel = "Examinar espelho";
        public string rotuloPainelCalibrado = "Ver painel da BIA";

        [Header("Objetos do banheiro")]
        public ElementoCalibravel[] elementos;
        [Tooltip("Quantas diferenças o jogador precisa corrigir (o X/3).")]
        [Min(1)] public int totalDeDiferencas = 3;

        [Header("Chave espelhada")]
        public ObjetoDeCamera chave;
        public TMP_Text textoChave;
        [Tooltip("Usa a chave da ficha do fragmento no texto do espelho.")]
        public bool usarChaveDoFragmento = true;

        [Header("Textos  ({0} = acertos, {1} = total)")]
        public string legendaCalibrando = "Calibração {0}/{1}     Deixe o banheiro igual à gravação";
        public string legendaCalibrado = "Imagem calibrada     [T] abrir terminal da BIA";
        public string legendaRestaurado = "Fragmento restaurado";
        public string avisoMelhorou = "Calibração {0}/{1}   <color=#7FFFA0>o sinal do painel melhorou</color>";
        public string avisoPiorou = "Calibração {0}/{1}   <color=#FF8A80>o sinal do painel piorou</color>";
        public string avisoCalibrado = "Calibração {0}/{1}   <color=#7FFFA0>imagem estabilizada. Volte ao espelho.</color>";
        [Tooltip("Marca gravada em EstadoPuzzles quando a calibração termina.")]
        public string marcaCalibrado = "banheiro_calibrado";

        public bool Calibrado { get; private set; }
        public int Diferencas
        {
            get
            {
                int n = 0;
                if (elementos != null) foreach (ElementoCalibravel e in elementos) if (e != null && !e.Certo) n++;
                return n;
            }
        }
        public int Acertos => Mathf.Clamp(totalDeDiferencas - Diferencas, 0, totalDeDiferencas);
        public float ChiadoAtual => Calibrado ? 0f : Mathf.Clamp01(Diferencas * chiadoPorDiferenca);

        private Transform jogador;
        private bool painelSelecionado;
        private ElementoCalibravel selecionado;

        private void Start()
        {
            if (textoChave != null && usarChaveDoFragmento && fragmento != null) textoChave.text = fragmento.chave;
            bool jaFeito = EstadoPuzzles.Marcado(marcaCalibrado) || (fragmento != null && EstadoPuzzles.Restaurado(fragmento.nome));
            if (jaFeito)
            {
                if (elementos != null) foreach (ElementoCalibravel e in elementos) if (e != null) e.DefinirEstado(e.estadoGravado);
                Calibrar(false);
            }
            else if (chave != null) chave.Liberar(false);
        }

        private void OnDisable() { GerenciadorDeTransicao.EsconderPrompt(this); }

        private void Update()
        {
            // Dentro da câmera deste puzzle: T abre o terminal quando a imagem estiver calibrada.
            if (ModoCamera.Ativo && ModoCamera.CameraAtual == numeroCamera)
            {
                if (Calibrado && !TerminalBIA.Aberto && ApertouT()) AbrirTerminal();
                return;
            }

            if (jogador == null)
            {
                Movimento mov = FindAnyObjectByType<Movimento>();
                if (mov == null) return;
                jogador = mov.transform;
            }
            if (SistemaDialogo.Ocupado || GerenciadorDeTransicao.Ocupado || EstadoPuzzles.TelaAberta)
            {
                GerenciadorDeTransicao.EsconderPrompt(this);
                return;
            }

            Selecionar();
            if (!painelSelecionado && selecionado == null) { GerenciadorDeTransicao.EsconderPrompt(this); return; }

            string rotulo = painelSelecionado ? (Calibrado ? rotuloPainelCalibrado : rotuloPainel) : selecionado.RotuloAtual;
            GerenciadorDeTransicao.MostrarPrompt(this, "[E] " + rotulo, jogador);
            if (!EntradaDialogo.ConsumirE()) return;
            if (painelSelecionado) AbrirCamera();
            else Interagir(selecionado);
        }

        /// <summary>Escolhe o ponto de interação mais próximo dentro do alcance.</summary>
        private void Selecionar()
        {
            painelSelecionado = false;
            selecionado = null;
            float menor = float.MaxValue;
            Vector2 pos = jogador.position;
            if (painel != null)
            {
                float d = Vector2.Distance(pos, painel.position);
                if (d <= alcancePainel) { menor = d; painelSelecionado = true; }
            }
            if (Calibrado || elementos == null) return;
            foreach (ElementoCalibravel e in elementos)
            {
                if (e == null || !e.isActiveAndEnabled) continue;
                float d = Vector2.Distance(pos, e.PontoAtual);
                if (d <= e.alcance && d < menor) { menor = d; selecionado = e; painelSelecionado = false; }
            }
        }

        private void Interagir(ElementoCalibravel elemento)
        {
            int antes = Diferencas;
            elemento.Alternar();
            int depois = Diferencas;
            if (depois == 0) { Calibrar(true); return; }
            string modelo = depois < antes ? avisoMelhorou : avisoPiorou;
            Inventario.MostrarAviso(string.Format(modelo, Acertos, totalDeDiferencas));
        }

        private void Calibrar(bool avisar)
        {
            Calibrado = true;
            EstadoPuzzles.Marcar(marcaCalibrado);
            if (chave != null) chave.Liberar(true);
            if (avisar) Inventario.MostrarAviso(string.Format(avisoCalibrado, totalDeDiferencas, totalDeDiferencas));
        }

        private void AbrirCamera()
        {
            GerenciadorDeTransicao.EsconderPrompt(this);
            ModoCamera.Abrir(numeroCamera, ChiadoAtual);
            AtualizarLegenda();
        }

        private void AbrirTerminal()
        {
            TerminalBIA.Abrir(fragmento, aoRestaurar: AtualizarLegenda, aoFechar: AtualizarLegenda);
        }

        private void AtualizarLegenda()
        {
            if (!ModoCamera.Ativo) return;
            string texto;
            if (fragmento != null && EstadoPuzzles.Restaurado(fragmento.nome)) texto = legendaRestaurado;
            else if (Calibrado) texto = legendaCalibrado;
            else texto = string.Format(legendaCalibrando, Acertos, totalDeDiferencas);
            ModoCamera.DefinirLegenda(texto);
        }

        private static bool ApertouT()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.T);
#endif
        }

        private void OnDrawGizmosSelected()
        {
            if (painel == null) return;
            Gizmos.color = new Color(0.4f, 0.85f, 1f, 0.8f);
            Gizmos.DrawWireSphere(painel.position, alcancePainel);
        }
    }
}
