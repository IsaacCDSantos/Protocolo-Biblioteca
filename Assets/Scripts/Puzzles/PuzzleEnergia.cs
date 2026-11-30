using System;
using System.Text;
using TMPro;
using UnityEngine;
using ProtocoloBiblioteca.Itens;

namespace ProtocoloBiblioteca.Puzzles
{
    [Serializable]
    public class CircuitoEnergia
    {
        public string letra = "A";
        [Tooltip("Etiqueta mostrada no painel (a corrupção trocou algumas).")]
        public string etiqueta = "Iluminação geral";
        [Tooltip("O que o circuito liga de verdade (confira no manual de manutenção).")]
        public string equipamentoReal = "Iluminação geral";
        [Range(0, 100)] public int carga = 20;
        [Tooltip("Marcado = a BIA precisa deste equipamento ligado.")]
        public bool necessario;
    }

    /// <summary>
    /// PUZZLE 4 – ENERGIA (Central Elétrica). O gerador de reserva aguenta 100%. A BIA precisa de três
    /// equipamentos ligados, mas a corrupção trocou etiquetas do painel. Cada circuito ligado soma a sua carga;
    /// passou de 100%, o disjuntor geral desarma tudo. O jogador descobre qual circuito é qual comparando
    /// quanto a carga sobe com a tabela do manual de manutenção (no carrinho de ferramentas).
    /// Com exatamente os três certos ligados, o gerador estabiliza e mostra o código de reativação.
    /// </summary>
    public class PuzzleEnergia : MonoBehaviour
    {
        [Header("Fragmento")]
        public FragmentoBIA fragmento;
        public string fragmentoNecessario = "ordem";

        [Header("Pontos de interação")]
        public PontoPuzzle bancada;
        public string rotuloBancada = "Usar painel do gerador";
        public PontoPuzzle manual;
        public string rotuloManual = "Ler manual de manutenção";

        [Header("Gerador")]
        [Range(0, 100)] public int cargaBase = 20;
        [Range(1, 200)] public int capacidade = 100;
        public CircuitoEnergia[] circuitos;
        [Min(0f)] public float esperaAposQueda = 4f;
        [Min(0f)] public float tempoEstabilizar = 3f;
        public string codigoReativacao = "GER-095";

        [Header("Textos")]
        public string titulo = "CENTRAL ELÉTRICA  //  GERADOR DE RESERVA";
        public string msgBloqueado = "ACESSO NEGADO. O painel só aceita comandos depois que a BIA restaurar o fragmento ORDEM.";
        public string pedidoBia = "BIA: preciso de três coisas ligadas: os meus servidores, as câmeras e a fechadura do Arquivo Zero. Nada além disso. O gerador não aguenta.";
        public string rodape = "Setas ↑↓: circuito     Enter: ligar / desligar     Esc: sair";
        public string rodapeEstavel = "T: abrir terminal da BIA     Esc: sair";
        [TextArea(4, 14)] public string textoManual =
            "MANUAL DE MANUTENÇÃO  //  CARGAS NOMINAIS DO GERADOR DE RESERVA\n\n" +
            "Carga base (sempre ligada) ........ 20%\n" +
            "Iluminação geral ..................... 20%\n" +
            "Servidores da BIA .................... 35%\n" +
            "Ar-condicionado ....................... 45%\n" +
            "Fechadura do Arquivo Zero ........ 25%\n" +
            "Câmeras de segurança .............. 15%\n" +
            "Elevador ................................... 40%\n\n" +
            "Capacidade máxima: 100%. Acima disso o disjuntor geral desarma.\n" +
            "Obs.: etiquetas do painel refeitas após a pane de março. CONFERIR.";

        private const string MarcaEstavel = "energia_estavel";
        private bool[] ligado;
        private GameObject janela, janelaManual;
        private TextMeshProUGUI tTitulo, tCorpo, tRodape, mTitulo, mCorpo, mRodape;
        private int selecionado;
        private string mensagem = "";
        private float bloqueadoAte, estabilizandoDesde = -1f;
        private bool aberta, manualAberto;

        private bool Restaurado => fragmento != null && EstadoPuzzles.Restaurado(fragmento.nome);
        private bool Estavel => EstadoPuzzles.Marcado(MarcaEstavel);

        private void Start()
        {
            ligado = new bool[circuitos.Length];
            if (Estavel || Restaurado)
                for (int i = 0; i < circuitos.Length; i++) ligado[i] = circuitos[i].necessario;
            if (bancada != null) { bancada.rotulo = rotuloBancada; bancada.Interagiu += Abrir; }
            if (manual != null) { manual.rotulo = rotuloManual; manual.Interagiu += AbrirManual; }
        }

        private void OnDestroy()
        {
            if (bancada != null) bancada.Interagiu -= Abrir;
            if (manual != null) manual.Interagiu -= AbrirManual;
            if (aberta || manualAberto) EstadoPuzzles.Soltar();
        }

        private int CargaTotal
        {
            get
            {
                int total = cargaBase;
                for (int i = 0; i < circuitos.Length; i++) if (ligado[i]) total += circuitos[i].carga;
                return total;
            }
        }

        private bool Correto
        {
            get
            {
                for (int i = 0; i < circuitos.Length; i++) if (ligado[i] != circuitos[i].necessario) return false;
                return true;
            }
        }

        // ---------------------------------------------------------------- abrir / fechar

        private void Abrir()
        {
            if (aberta || manualAberto) return;
            if (!string.IsNullOrEmpty(fragmentoNecessario) && !EstadoPuzzles.Restaurado(fragmentoNecessario))
            {
                Inventario.MostrarAviso(msgBloqueado);
                return;
            }
            if (janela == null) janela = UIPuzzle.Janela("TelaGerador", new Vector2(1000f, 580f), out tTitulo, out tCorpo, out tRodape);
            janela.SetActive(true);
            aberta = true;
            EstadoPuzzles.Travar();
            mensagem = Estavel ? "" : pedidoBia;
            Redesenhar();
        }

        private void Fechar()
        {
            if (!aberta) return;
            aberta = false;
            janela.SetActive(false);
            EstadoPuzzles.Soltar();
        }

        private void AbrirManual()
        {
            if (aberta || manualAberto) return;
            if (janelaManual == null)
                janelaManual = UIPuzzle.Janela("TelaManual", new Vector2(760f, 520f), out mTitulo, out mCorpo, out mRodape);
            mTitulo.text = "Carrinho de ferramentas — manual plastificado";
            mCorpo.text = textoManual;
            mRodape.text = "E ou Esc: guardar o manual";
            janelaManual.SetActive(true);
            manualAberto = true;
            aberturaManual = Time.frameCount;
            EstadoPuzzles.Travar();
        }

        private int aberturaManual;

        // ---------------------------------------------------------------- lógica

        private void Update()
        {
            if (manualAberto)
            {
                if (Time.frameCount > aberturaManual && (UIPuzzle.Apertou(TeclaPuzzle.Esc) || UIPuzzle.Apertou(TeclaPuzzle.E)))
                {
                    manualAberto = false;
                    janelaManual.SetActive(false);
                    EstadoPuzzles.Soltar();
                }
                return;
            }
            if (!aberta || TerminalBIA.Aberto) return;
            if (UIPuzzle.Apertou(TeclaPuzzle.Esc)) { Fechar(); return; }

            // Estabilizando: espera alguns segundos com os circuitos certos.
            if (estabilizandoDesde >= 0f)
            {
                if (Time.unscaledTime - estabilizandoDesde >= tempoEstabilizar)
                {
                    estabilizandoDesde = -1f;
                    EstadoPuzzles.Marcar(MarcaEstavel);
                    mensagem = UIPuzzle.Cor(new Color32(127, 255, 160, 255), "GERADOR ESTÁVEL.") + "  Código de reativação gravado no registro: " +
                               UIPuzzle.Cor(new Color32(255, 217, 89, 255), "<b>" + codigoReativacao + "</b>");
                }
                Redesenhar();
                return;
            }

            if (Estavel)
            {
                if (!Restaurado && UIPuzzle.Apertou(TeclaPuzzle.T)) TerminalBIA.Abrir(fragmento, aoRestaurar: Redesenhar, aoFechar: Redesenhar);
                return;
            }
            if (Time.unscaledTime < bloqueadoAte) { Redesenhar(); return; }

            if (UIPuzzle.Apertou(TeclaPuzzle.Cima)) { selecionado = (selecionado + circuitos.Length - 1) % circuitos.Length; Redesenhar(); }
            if (UIPuzzle.Apertou(TeclaPuzzle.Baixo)) { selecionado = (selecionado + 1) % circuitos.Length; Redesenhar(); }
            if (UIPuzzle.Apertou(TeclaPuzzle.Enter)) Alternar(selecionado);
        }

        private void Alternar(int i)
        {
            int antes = CargaTotal;
            ligado[i] = !ligado[i];
            int depois = CargaTotal;
            string letra = circuitos[i].letra;

            if (depois > capacidade)
            {
                for (int k = 0; k < ligado.Length; k++) ligado[k] = false;
                bloqueadoAte = Time.unscaledTime + esperaAposQueda;
                mensagem = UIPuzzle.Cor(new Color32(255, 90, 80, 255), "SOBRECARGA (" + depois + "%)! O disjuntor geral desarmou. Todos os circuitos foram desligados.") +
                           "\nReligando o gerador...";
                Redesenhar();
                return;
            }

            int diferenca = depois - antes;
            mensagem = "Circuito " + letra + (ligado[i] ? " ligado" : " desligado") + ":  carga " +
                       (diferenca >= 0 ? "+" : "") + diferenca + "%   (" + antes + "% → " + depois + "%)";
            if (Correto)
            {
                estabilizandoDesde = Time.unscaledTime;
                mensagem += "\n" + UIPuzzle.Cor(UIPuzzle.CorTitulo, "BIA: ...estou sentindo os servidores. Segure assim. Estabilizando o gerador...");
            }
            Redesenhar();
        }

        // ---------------------------------------------------------------- desenho

        private void Redesenhar()
        {
            if (janela == null || !janela.activeSelf) return;
            tTitulo.text = titulo;
            int total = CargaTotal;
            StringBuilder sb = new StringBuilder();

            int blocos = Mathf.Clamp(Mathf.RoundToInt(total / 5f), 0, 20);
            Color corBarra = total > 90 ? new Color32(255, 170, 70, 255) : new Color32(127, 255, 160, 255);
            if (Time.unscaledTime < bloqueadoAte) { corBarra = new Color32(255, 90, 80, 255); blocos = 0; }
            sb.AppendLine("CARGA   [" + UIPuzzle.Cor(corBarra, new string('█', blocos)) + UIPuzzle.Cor(UIPuzzle.CorRodape, new string('░', 20 - blocos)) + "]   " +
                          (Time.unscaledTime < bloqueadoAte ? "--" : total.ToString()) + "% / " + capacidade + "%");
            sb.AppendLine(UIPuzzle.Cor(UIPuzzle.CorRodape, "carga base do gerador: " + cargaBase + "%")).AppendLine();

            for (int i = 0; i < circuitos.Length; i++)
            {
                bool sel = i == selecionado && !Estavel;
                string seta = sel ? UIPuzzle.Cor(UIPuzzle.CorTitulo, "> ") : "   ";
                string estado = ligado[i] ? UIPuzzle.Cor(new Color32(127, 255, 160, 255), "[ ON  ]") : UIPuzzle.Cor(UIPuzzle.CorRodape, "[ OFF ]");
                sb.AppendLine(seta + "Disjuntor " + circuitos[i].letra + "   " + estado + "   " + circuitos[i].etiqueta);
            }
            sb.AppendLine();
            if (Restaurado) sb.AppendLine(UIPuzzle.Cor(new Color32(255, 217, 89, 255), "Fragmento ENERGIA restaurado. A fechadura do Arquivo Zero tem energia."));
            else if (estabilizandoDesde >= 0f)
            {
                float p = Mathf.Clamp01((Time.unscaledTime - estabilizandoDesde) / tempoEstabilizar);
                sb.AppendLine(mensagem).AppendLine("Estabilizando " + new string('.', 1 + (int)(p * 10)));
            }
            else sb.AppendLine(mensagem);
            tCorpo.text = sb.ToString();
            tRodape.text = Estavel ? rodapeEstavel : rodape;
        }
    }
}
