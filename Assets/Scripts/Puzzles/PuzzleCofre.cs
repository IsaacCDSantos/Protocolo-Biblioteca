using System.Text;
using TMPro;
using UnityEngine;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Itens;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// PUZZLE 5 – NÚCLEO (Arquivo Zero). Três pontos de pista e o cofre:
    ///  • Computador: registro de restaurações (fragmentos e chaves, na ordem em que foram restaurados).
    ///  • Mural: bilhete da Laura, bibliotecária da noite: a senha é a ÚLTIMA letra de cada chave, na ordem.
    ///  • Teclado do cofre: 4 caracteres. A BIA corrompida sugere "a primeira letra" (armadilha).
    ///  • Núcleo: depois do cofre aberto, o terminal final. A chave é a própria senha do cofre e o comando
    ///    aceita --purgar, que decide o final (BIA limpa x BIA corrompida).
    /// </summary>
    public class PuzzleCofre : MonoBehaviour
    {
        [Header("Fragmento final")]
        public FragmentoBIA fragmento;
        public string fragmentoNecessario = "energia";
        [Min(1)] public int chavesNaSenha = 4;

        [Header("Pontos de interação")]
        public PontoPuzzle computador;
        public PontoPuzzle mural;
        public PontoPuzzle teclado;
        public PontoPuzzle nucleo;

        [Header("Textos")]
        [TextArea(4, 12)] public string bilhete =
            "Um bilhete preso no mural, com a letra apressada:\n\n" +
            "\"Se alguém ler isto: NÃO CONFIE NA BIA. Não é culpa dela. É o módulo de sincronização.\n\n" +
            "Mudei a senha do cofre para ela não conseguir abrir sozinha. A senha é a ÚLTIMA letra de cada chave " +
            "de restauração, na ordem em que as memórias voltaram. O registro fica no computador da mesa.\n\n" +
            "Se ela disser outra coisa, é a corrupção falando.\"\n\n" +
            "— Laura, turno da noite";
        public string dicaCorrompida = "BIA: a senha... é a PRIMEIRA letra de cada chave. Tenho certeza. Quase certeza.";
        public string msgSemEnergia = "O teclado do cofre está apagado.";
        public string msgNucleoFechado = "O vidro do cofre está trancado. O teclado fica ao lado.";

        public const string MarcaCofre = "cofre_aberto";
        public const string MarcaSaida = "saida_liberada";
        public const string MarcaPurgada = "bia_purgada";

        private GameObject janela;
        private TextMeshProUGUI tTitulo, tCorpo, tRodape;
        private enum Modo { Nenhum, Registro, Bilhete, Teclado }
        private Modo modo;
        private string digitado = "";
        private string mensagem = "";
        private int erros, frameAbertura;
        private float bloqueadoAte;
        private FragmentoBIA fragmentoDaPartida;

        private bool CofreAberto => EstadoPuzzles.Marcado(MarcaCofre);

        private void Start()
        {
            if (computador != null) { computador.rotulo = "Ligar computador da mesa"; computador.Interagiu += AbrirRegistro; }
            if (mural != null) { mural.rotulo = "Ler o mural"; mural.Interagiu += AbrirBilhete; }
            if (teclado != null) { teclado.rotulo = "Usar teclado do cofre"; teclado.Interagiu += AbrirTeclado; }
            if (nucleo != null) { nucleo.rotulo = "Acessar o núcleo da BIA"; nucleo.Interagiu += AbrirNucleo; }
        }

        private void OnDestroy()
        {
            if (computador != null) computador.Interagiu -= AbrirRegistro;
            if (mural != null) mural.Interagiu -= AbrirBilhete;
            if (teclado != null) teclado.Interagiu -= AbrirTeclado;
            if (nucleo != null) nucleo.Interagiu -= AbrirNucleo;
            if (modo != Modo.Nenhum) EstadoPuzzles.Soltar();
            if (fragmentoDaPartida != null) Destroy(fragmentoDaPartida);
        }

        /// <summary>Senha = última letra de cada chave, na ordem em que os fragmentos foram restaurados.</summary>
        public string SenhaCerta()
        {
            StringBuilder sb = new StringBuilder();
            var chaves = EstadoPuzzles.Chaves;
            for (int i = 0; i < chaves.Count && sb.Length < chavesNaSenha; i++)
            {
                string c = TerminalBIA.NormalizarChave(chaves[i].Value);
                if (c.Length > 0) sb.Append(c[c.Length - 1]);
            }
            return sb.ToString();
        }

        // ---------------------------------------------------------------- janelas

        private void Mostrar(Modo novo)
        {
            if (janela == null) janela = UIPuzzle.Janela("TelaArquivoZero", new Vector2(900f, 520f), out tTitulo, out tCorpo, out tRodape);
            janela.SetActive(true);
            if (modo == Modo.Nenhum) EstadoPuzzles.Travar();
            modo = novo;
            frameAbertura = Time.frameCount;
            Redesenhar();
        }

        private void Fechar()
        {
            if (modo == Modo.Nenhum) return;
            modo = Modo.Nenhum;
            janela.SetActive(false);
            EstadoPuzzles.Soltar();
        }

        private void AbrirRegistro() { if (modo == Modo.Nenhum) Mostrar(Modo.Registro); }
        private void AbrirBilhete() { if (modo == Modo.Nenhum) Mostrar(Modo.Bilhete); }

        private void AbrirTeclado()
        {
            if (modo != Modo.Nenhum) return;
            if (!string.IsNullOrEmpty(fragmentoNecessario) && !EstadoPuzzles.Restaurado(fragmentoNecessario))
            { Inventario.MostrarAviso(msgSemEnergia); return; }
            digitado = "";
            mensagem = CofreAberto ? "Cofre destrancado." : "";
            Mostrar(Modo.Teclado);
        }

        private void AbrirNucleo()
        {
            if (!CofreAberto) { Inventario.MostrarAviso(msgNucleoFechado); return; }
            if (fragmento == null) return;
            // Cópia da ficha só para esta partida: a chave é a senha do cofre, que depende da ordem do jogador.
            if (fragmentoDaPartida == null)
            {
                fragmentoDaPartida = Instantiate(fragmento);
                fragmentoDaPartida.name = fragmento.name;
            }
            fragmentoDaPartida.chave = SenhaCerta();
            TerminalBIA.Abrir(fragmentoDaPartida, aoRestaurar: AoRestaurarNucleo);
        }

        private void AoRestaurarNucleo()
        {
            EstadoPuzzles.Marcar(MarcaSaida);
            if (TerminalBIA.UsouOpcaoExtra) EstadoPuzzles.Marcar(MarcaPurgada);
            else EstadoPuzzles.Desmarcar(MarcaPurgada);
            EstadoNarrativo.Objetivo = "A saída principal foi liberada. Volte ao térreo e saia antes das 6h.";
        }

        // ---------------------------------------------------------------- teclado

        private void Update()
        {
            if (modo == Modo.Nenhum || Time.frameCount <= frameAbertura) return;
            if (UIPuzzle.Apertou(TeclaPuzzle.Esc)) { Fechar(); return; }

            if (modo != Modo.Teclado)
            {
                if (UIPuzzle.Apertou(TeclaPuzzle.E)) Fechar();
                return;
            }
            if (CofreAberto || Time.unscaledTime < bloqueadoAte) { Redesenhar(); return; }

            bool mudou = false;
            foreach (char c in UIPuzzle.LetrasDigitadas())
                if (digitado.Length < chavesNaSenha) { digitado += c; mudou = true; }
            if (UIPuzzle.Apertou(TeclaPuzzle.Backspace) && digitado.Length > 0) { digitado = digitado.Substring(0, digitado.Length - 1); mudou = true; }
            if (UIPuzzle.Apertou(TeclaPuzzle.Enter)) { Testar(); mudou = true; }
            if (mudou) Redesenhar();
        }

        private void Testar()
        {
            if (digitado.Length < chavesNaSenha) { mensagem = "A senha tem " + chavesNaSenha + " caracteres."; return; }
            if (digitado == SenhaCerta())
            {
                EstadoPuzzles.Marcar(MarcaCofre);
                mensagem = UIPuzzle.Cor(new Color32(127, 255, 160, 255), "ACESSO PERMITIDO. O vidro do cofre destravou.");
                EstadoNarrativo.Objetivo = "Acessar o núcleo da BIA, dentro do cofre do Arquivo Zero.";
                return;
            }
            erros++;
            bloqueadoAte = Time.unscaledTime + 3f;
            mensagem = UIPuzzle.Cor(new Color32(255, 90, 80, 255), "SENHA INCORRETA. Teclado bloqueado por 3 segundos.");
            if (erros == 1) mensagem += "\n" + UIPuzzle.Cor(UIPuzzle.CorTitulo, dicaCorrompida);
            else if (erros >= 3) mensagem += "\n" + UIPuzzle.Cor(UIPuzzle.CorRodape, "(Talvez valha reler o mural e o registro do computador.)");
            digitado = "";
        }

        // ---------------------------------------------------------------- desenho

        private void Redesenhar()
        {
            if (janela == null || !janela.activeSelf) return;
            StringBuilder sb = new StringBuilder();
            switch (modo)
            {
                case Modo.Registro:
                    tTitulo.text = "ARQUIVO ZERO  //  REGISTRO DE RESTAURAÇÕES DA BIA";
                    sb.AppendLine("Memórias restauradas nesta noite, na ordem em que voltaram:").AppendLine();
                    var chaves = EstadoPuzzles.Chaves;
                    if (chaves.Count == 0) sb.AppendLine(UIPuzzle.Cor(UIPuzzle.CorRodape, "(nenhum registro)"));
                    for (int i = 0; i < chaves.Count; i++)
                        sb.AppendLine((i + 1).ToString("00") + "    " + chaves[i].Key.ToUpperInvariant().PadRight(12) + "   chave: " +
                                      UIPuzzle.Cor(new Color32(255, 217, 89, 255), chaves[i].Value));
                    tRodape.text = "E ou Esc: sair";
                    break;
                case Modo.Bilhete:
                    tTitulo.text = "Mural do Arquivo Zero";
                    sb.Append(bilhete);
                    tRodape.text = "E ou Esc: sair";
                    break;
                case Modo.Teclado:
                    tTitulo.text = "COFRE  //  ARQUIVO ZERO";
                    sb.AppendLine("Digite a senha de " + chavesNaSenha + " caracteres:").AppendLine();
                    StringBuilder visor = new StringBuilder();
                    for (int i = 0; i < chavesNaSenha; i++) visor.Append(i < digitado.Length ? digitado[i] + " " : "_ ");
                    sb.AppendLine("<size=48>" + UIPuzzle.Cor(UIPuzzle.CorTitulo, visor.ToString()) + "</size>").AppendLine();
                    if (Time.unscaledTime < bloqueadoAte) sb.AppendLine(UIPuzzle.Cor(new Color32(255, 90, 80, 255), "BLOQUEADO " + Mathf.CeilToInt(bloqueadoAte - Time.unscaledTime) + "s"));
                    sb.AppendLine(mensagem);
                    tRodape.text = CofreAberto ? "Esc: sair" : "Letras e números: digitar     Backspace: apagar     Enter: confirmar     Esc: sair";
                    break;
            }
            tCorpo.text = sb.ToString();
        }
    }
}
