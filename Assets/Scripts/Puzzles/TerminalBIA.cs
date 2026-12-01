using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using ProtocoloBiblioteca.Dialogos;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
using ProtocoloBiblioteca.Efeitos;
#endif

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Terminal de restauração da BIA, digitado no teclado de verdade.
    /// Prefab em Assets/Resources/Puzzles/TerminalBIA (montado por Tools > Protocolo Biblioteca > Puzzles).
    /// Uso por código: TerminalBIA.Abrir(fragmento, aoRestaurar, aoFechar).
    /// Comandos aceitos: restaurar --fragmento &lt;nome&gt; --chave &lt;chave&gt;, ajuda, dica, limpar, sair (ou Esc).
    /// </summary>
    public class TerminalBIA : MonoBehaviour
    {
        private const string CaminhoPrefab = "Puzzles/TerminalBIA";

        [Header("Referências (preenchidas pelo MontarPuzzles)")]
        public TMP_Text titulo;
        public TMP_Text historico;
        public TMP_Text linhaDigitada;
        public TMP_Text rodape;

        [Header("Textos fixos")]
        public string textoTitulo = "BIA  //  TERMINAL DE RESTAURAÇÃO DE MEMÓRIA";
        public string textoRodape = "Enter: enviar     Seta para cima: repetir     Esc: sair     Comandos: ajuda, dica, limpar";
        public string prefixoJogador = "paulo@biblioteca:~$ ";
        public string prefixoBia = "BIA: ";
        public string prefixoErro = "[ERRO] ";
        public string textoConexao = "Conexão com a BIA estabelecida.";

        [Header("Cores")]
        public Color corJogador = new Color(0.86f, 0.9f, 0.95f);
        public Color corBia = new Color(0.45f, 1f, 0.72f);
        public Color corErro = new Color(1f, 0.47f, 0.42f);
        public Color corSistema = new Color(0.55f, 0.65f, 0.76f);
        public Color corSucesso = new Color(1f, 0.85f, 0.35f);

        [Header("Comportamento")]
        [Min(5)] public int maxLinhas = 60;
        [Tooltip("Segundos entre cada linha da BIA aparecer.")]
        [Min(0f)] public float intervaloEntreLinhas = 0.35f;
        [Min(4)] public int maxCaracteres = 80;

        [Header("Palavras dos comandos")]
        public string comandoRestaurar = "restaurar";
        public string opcaoFragmento = "--fragmento";
        public string opcaoChave = "--chave";
        public string comandoAjuda = "ajuda";
        public string comandoDica = "dica";
        public string comandoLimpar = "limpar";
        public string comandoSair = "sair";

        [Header("Mensagens  ({valor} = o que o jogador digitou, {fragmento}, {n} = tamanho da chave, {digitados})")]
        [TextArea(1, 3)] public string msgVazio = "Digite um comando. Se precisar, digite: ajuda";
        [TextArea(1, 3)] public string msgAjudaCompleta = "O comando tem três partes, separadas por espaço:\nrestaurar  = a ação de reconstruir uma memória\n--fragmento <nome>  = qual memória\n--chave <código>  = o código que prova que o registro é verdadeiro\nSe travar, digite: dica";
        [TextArea(1, 3)] public string msgAjudaReduzida = "restaurar --fragmento <nome> --chave <código>   (ou: dica)";
        [TextArea(1, 3)] public string erroComandoCompleto = "\"{valor}\" não é um comando que eu reconheço. A restauração sempre começa com a palavra restaurar.";
        [TextArea(1, 3)] public string erroComandoReduzido = "Comando desconhecido: {valor}";
        [TextArea(1, 3)] public string erroOpcaoCompleto = "Não entendi \"{valor}\". Depois de restaurar, escreva --fragmento e o nome, depois --chave e o código.";
        [TextArea(1, 3)] public string erroOpcaoReduzido = "Opção desconhecida: {valor}";
        [TextArea(1, 3)] public string erroSemFragmentoCompleto = "Falta dizer qual memória restaurar. Escreva --fragmento, um espaço e o nome do fragmento.";
        [TextArea(1, 3)] public string erroSemFragmentoReduzido = "Falta --fragmento.";
        [TextArea(1, 3)] public string erroFragmentoCompleto = "Não existe fragmento chamado \"{valor}\". Confira letra por letra o nome depois de --fragmento.";
        [TextArea(1, 3)] public string erroFragmentoReduzido = "Fragmento \"{valor}\" não encontrado.";
        [TextArea(1, 3)] public string erroSemChaveCompleto = "Falta a chave. Escreva --chave, um espaço e o código de {n} caracteres.";
        [TextArea(1, 3)] public string erroSemChaveReduzido = "Falta --chave.";
        [TextArea(1, 3)] public string erroChaveCompleto = "A chave \"{valor}\" foi recusada. A chave certa tem {n} caracteres e você digitou {digitados}. Confira cada letra, cada número e a ordem.";
        [TextArea(1, 3)] public string erroChaveReduzido = "Chave recusada para o fragmento {fragmento}.";
        [TextArea(1, 3)] public string msgJaRestaurado = "O fragmento {fragmento} já foi restaurado.";
        [TextArea(1, 3)] public string msgSucesso = "[ OK ] Fragmento {fragmento} restaurado.";
        [TextArea(1, 3)] public string msgSemDicas = "Ainda não sei o bastante para te ajudar. Observe o ambiente.";

        public static TerminalBIA Atual { get; private set; }
        public static bool Aberto => Atual != null && Atual.aberto;
        /// <summary>Frame em que o terminal fechou (para o Esc que fechou o terminal não fechar a câmera junto).</summary>
        public static int UltimoFrameFechado { get; private set; } = -1;
        public FragmentoBIA Fragmento => fragmento;
        /// <summary>true se a última restauração usou a opção extra do fragmento (ex.: --purgar).</summary>
        public static bool UsouOpcaoExtra { get; private set; }
        private bool opcaoExtraDigitada;

        private readonly List<string> linhas = new List<string>();
        private readonly Queue<string> fila = new Queue<string>();
        private FragmentoBIA fragmento;
        private Action aoRestaurar;
        private Action aoFechar;
        private string digitado = "";
        private string ultimoComando = "";
        private int proximaDica;
        private int frameAbertura;
        private bool aberto;
        private float proximaLinhaEm;
        private float apagarDesde = -1f;
        private float proximoApagar;
        private bool redesenhar;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        private Keyboard tecladoInscrito;
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar() { Atual = null; UsouOpcaoExtra = false; }

        // ---------------------------------------------------------------- abrir / fechar

        /// <summary>Abre o terminal para um fragmento. aoRestaurar é chamado no momento em que a chave é aceita.</summary>
        public static TerminalBIA Abrir(FragmentoBIA fragmento, Action aoRestaurar = null, Action aoFechar = null)
        {
            if (fragmento == null) { Debug.LogWarning("[Terminal BIA] Nenhum fragmento configurado."); return null; }
            if (Atual == null)
            {
                TerminalBIA prefab = Resources.Load<TerminalBIA>(CaminhoPrefab);
                if (prefab == null)
                {
                    Debug.LogError("[Terminal BIA] Prefab não encontrado em Resources/" + CaminhoPrefab +
                                   ". Rode Tools > Protocolo Biblioteca > Puzzles > 1. Montar base.");
                    return null;
                }
                Atual = Instantiate(prefab);
                Atual.name = "TerminalBIA";
            }
            Atual.Iniciar(fragmento, aoRestaurar, aoFechar);
            return Atual;
        }

        public static void FecharAtual() { if (Atual != null) Atual.Fechar(); }

        private void Awake()
        {
            if (Atual == null) Atual = this;
            if (!aberto) gameObject.SetActive(false);
        }

        private void Iniciar(FragmentoBIA novo, Action restaurou, Action fechou)
        {
            bool outroFragmento = fragmento != novo;
            fragmento = novo;
            aoRestaurar = restaurou;
            aoFechar = fechou;
            gameObject.SetActive(true);
            if (!aberto) { aberto = true; EstadoPuzzles.Travar(); }
            Inscrever();
            frameAbertura = Time.frameCount;
            digitado = "";
            if (titulo != null) titulo.text = textoTitulo;
            if (rodape != null) rodape.text = textoRodape;

            if (outroFragmento || linhas.Count == 0)
            {
                linhas.Clear();
                fila.Clear();
                proximaDica = 0;
                Sistema(textoConexao);
                if (EstadoPuzzles.Restaurado(fragmento.nome)) Bia(Formatar(msgJaRestaurado, ""));
                else if (fragmento.apresentacao != null) foreach (string fala in fragmento.apresentacao) Bia(fala);
            }
            redesenhar = true;
        }

        public void Fechar()
        {
            if (!aberto) return;
            aberto = false;
            UltimoFrameFechado = Time.frameCount;
            Desinscrever();
            while (fila.Count > 0) AdicionarLinha(fila.Dequeue()); // o histórico fica completo para a próxima vez
            gameObject.SetActive(false);
            EstadoPuzzles.Soltar();
            Action callback = aoFechar;
            aoFechar = null;
            callback?.Invoke();
        }

        private void OnDestroy()
        {
            Desinscrever();
            if (aberto) { aberto = false; EstadoPuzzles.Soltar(); }
            if (Atual == this) Atual = null;
        }

        // ---------------------------------------------------------------- teclado

        private void Inscrever()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (tecladoInscrito != null) return;
            tecladoInscrito = Keyboard.current;
            if (tecladoInscrito != null) tecladoInscrito.onTextInput += AoDigitar;
#endif
        }

        private void Desinscrever()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (tecladoInscrito != null) tecladoInscrito.onTextInput -= AoDigitar;
            tecladoInscrito = null;
#endif
        }

        private void AoDigitar(char c)
        {
            // Ignora a tecla que abriu o terminal (o E da interação) e caracteres de controle.
            if (!aberto || Time.frameCount <= frameAbertura) return;
            if (char.IsControl(c) || c == '<' || c == '>') return;
            if (digitado.Length >= maxCaracteres) return;
            digitado += c;
            Sons.Tocar(Som.TerminalTecla);
            redesenhar = true;
        }

        private void Update()
        {
            if (!aberto) return;
            if (Atual == null) Atual = this;

            if (fila.Count > 0 && Time.unscaledTime >= proximaLinhaEm)
            {
                AdicionarLinha(fila.Dequeue());
                proximaLinhaEm = Time.unscaledTime + intervaloEntreLinhas;
            }

            if (Time.frameCount > frameAbertura)
            {
#if !(ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)
                foreach (char c in Input.inputString) if (c != '\b' && c != '\n' && c != '\r') AoDigitar(c);
#endif
                if (Apertou(Tecla.Esc)) { Fechar(); return; }
                if (Apertou(Tecla.Enter)) Enviar();
                else if (Apertou(Tecla.Cima) && ultimoComando.Length > 0) { digitado = ultimoComando; redesenhar = true; }
                ApagarComBackspace();
            }

            AtualizarLinhaDigitada();
            if (redesenhar) Redesenhar();
        }

        private void ApagarComBackspace()
        {
            if (Apertou(Tecla.Backspace)) { Apagar(); apagarDesde = Time.unscaledTime; proximoApagar = apagarDesde + 0.4f; return; }
            if (!Segurando(Tecla.Backspace)) { apagarDesde = -1f; return; }
            if (apagarDesde >= 0f && Time.unscaledTime >= proximoApagar) { Apagar(); proximoApagar = Time.unscaledTime + 0.04f; }
        }

        private void Apagar()
        {
            if (digitado.Length == 0) return;
            digitado = digitado.Substring(0, digitado.Length - 1);
        }

        // ---------------------------------------------------------------- comandos

        private bool Detalhado => fragmento == null || fragmento.nivelAjuda == NivelAjuda.Completa;

        private void Enviar()
        {
            string texto = digitado.Trim();
            digitado = "";
            while (fila.Count > 0) AdicionarLinha(fila.Dequeue()); // respondeu antes das falas acabarem: mostra o resto
            AdicionarLinha(Cor(corJogador, prefixoJogador + texto));
            if (texto.Length == 0) { Sistema(msgVazio); return; }
            ultimoComando = texto;
            Processar(texto);
        }

        private void Processar(string texto)
        {
            string[] partes = texto.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            string comando = EstadoPuzzles.Normalizar(partes[0]);

            if (comando == EstadoPuzzles.Normalizar(comandoAjuda) || comando == "help" || comando == "?")
            { Bia(Detalhado ? msgAjudaCompleta : msgAjudaReduzida); return; }
            if (comando == EstadoPuzzles.Normalizar(comandoDica)) { DarDica(); return; }
            if (comando == EstadoPuzzles.Normalizar(comandoLimpar)) { linhas.Clear(); fila.Clear(); redesenhar = true; return; }
            if (comando == EstadoPuzzles.Normalizar(comandoSair)) { Fechar(); return; }
            if (comando != EstadoPuzzles.Normalizar(comandoRestaurar))
            { Erro(Detalhado ? erroComandoCompleto : erroComandoReduzido, partes[0]); return; }

            string valorFragmento = null, valorChave = null;
            opcaoExtraDigitada = false;
            string opExtra = fragmento != null ? EstadoPuzzles.Normalizar(fragmento.opcaoExtra) : "";
            string opFragmento = EstadoPuzzles.Normalizar(opcaoFragmento);
            string opChave = EstadoPuzzles.Normalizar(opcaoChave);
            for (int i = 1; i < partes.Length; i++)
            {
                string parte = EstadoPuzzles.Normalizar(partes[i]);
                bool temValor = i + 1 < partes.Length && !partes[i + 1].StartsWith("-");
                if (parte == opFragmento) valorFragmento = temValor ? partes[++i] : "";
                else if (parte == opChave) valorChave = temValor ? partes[++i] : "";
                else if (opExtra.Length > 0 && parte == opExtra) opcaoExtraDigitada = true;
                else { Erro(Detalhado ? erroOpcaoCompleto : erroOpcaoReduzido, partes[i]); return; }
            }

            if (string.IsNullOrEmpty(valorFragmento))
            { Erro(Detalhado ? erroSemFragmentoCompleto : erroSemFragmentoReduzido, ""); return; }
            if (EstadoPuzzles.Normalizar(valorFragmento) != EstadoPuzzles.Normalizar(fragmento.nome))
            { Erro(Detalhado ? erroFragmentoCompleto : erroFragmentoReduzido, valorFragmento); return; }
            if (EstadoPuzzles.Restaurado(fragmento.nome))
            { Bia(Formatar(msgJaRestaurado, valorFragmento)); return; }
            if (string.IsNullOrEmpty(valorChave))
            { Erro(Detalhado ? erroSemChaveCompleto : erroSemChaveReduzido, ""); return; }
            if (NormalizarChave(valorChave) != NormalizarChave(fragmento.chave))
            { Erro(Detalhado ? erroChaveCompleto : erroChaveReduzido, valorChave); return; }

            Restaurar();
        }

        private void Restaurar()
        {
            UsouOpcaoExtra = opcaoExtraDigitada;
            EstadoPuzzles.RegistrarChave(fragmento.nome, fragmento.chave);
            EstadoPuzzles.Restaurar(fragmento.nome);
            if (!string.IsNullOrEmpty(fragmento.marcarAoRestaurar)) EstadoPuzzles.Marcar(fragmento.marcarAoRestaurar);
            if (!string.IsNullOrEmpty(fragmento.novoObjetivo)) EstadoNarrativo.Objetivo = fragmento.novoObjetivo;

            Enfileirar(Cor(corSucesso, Formatar(msgSucesso, "")));
            if (fragmento.respostaSucesso != null) foreach (string fala in fragmento.respostaSucesso) Bia(fala);

            Action callback = aoRestaurar;
            aoRestaurar = null;
            callback?.Invoke();
        }

        private void DarDica()
        {
            if (fragmento.dicas == null || fragmento.dicas.Length == 0) { Bia(msgSemDicas); return; }
            int indice = Mathf.Min(proximaDica, fragmento.dicas.Length - 1);
            proximaDica++;
            Bia(fragmento.dicas[indice]);
        }

        // ---------------------------------------------------------------- linhas

        private void Bia(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return;
            foreach (string linha in texto.Split('\n')) Enfileirar(Cor(corBia, prefixoBia + linha));
        }

        private void Sistema(string texto)
        {
            foreach (string linha in texto.Split('\n')) Enfileirar(Cor(corSistema, linha));
        }

        private void Erro(string modelo, string valor)
        {
            Sons.Tocar(Som.TerminalErro);
            foreach (string linha in Formatar(modelo, valor).Split('\n')) AdicionarLinha(Cor(corErro, prefixoErro + linha));
        }

        private void Enfileirar(string linhaFormatada)
        {
            if (fila.Count == 0 && Time.unscaledTime >= proximaLinhaEm)
            {
                AdicionarLinha(linhaFormatada);
                proximaLinhaEm = Time.unscaledTime + intervaloEntreLinhas;
            }
            else fila.Enqueue(linhaFormatada);
        }

        private void AdicionarLinha(string linhaFormatada)
        {
            linhas.Add(linhaFormatada);
            while (linhas.Count > maxLinhas) linhas.RemoveAt(0);
            redesenhar = true;
        }

        private void Redesenhar()
        {
            redesenhar = false;
            if (historico != null) historico.text = string.Join("\n", linhas);
        }

        private void AtualizarLinhaDigitada()
        {
            if (linhaDigitada == null) return;
            bool cursorVisivel = Mathf.Repeat(Time.unscaledTime, 1f) < 0.55f;
            linhaDigitada.text = "<color=#" + ColorUtility.ToHtmlStringRGB(corJogador) + ">" + prefixoJogador + digitado +
                                 (cursorVisivel ? "_" : "<alpha=#00>_") + "</color>";
        }

        private string Formatar(string modelo, string valor)
        {
            string chaveCerta = fragmento != null ? NormalizarChave(fragmento.chave) : "";
            return (modelo ?? "")
                .Replace("{valor}", Limpar(valor))
                .Replace("{fragmento}", fragmento != null ? fragmento.nomeExibido : "")
                .Replace("{n}", chaveCerta.Length.ToString())
                .Replace("{digitados}", NormalizarChave(valor).Length.ToString());
        }

        private static string Cor(Color cor, string texto) =>
            "<color=#" + ColorUtility.ToHtmlStringRGB(cor) + ">" + texto + "</color>";

        private static string Limpar(string texto) =>
            string.IsNullOrEmpty(texto) ? "" : texto.Replace("<", "").Replace(">", "");

        /// <summary>Maiúsculas, sem acentos, sem espaços e sem hífens ("4r7-b" vira "4R7B").</summary>
        public static string NormalizarChave(string chave)
        {
            string n = EstadoPuzzles.Normalizar(chave).ToUpperInvariant();
            StringBuilder sb = new StringBuilder(n.Length);
            foreach (char c in n) if (c != '-' && c != ' ' && c != '_') sb.Append(c);
            return sb.ToString();
        }

        // ---------------------------------------------------------------- leitura de teclas

        private enum Tecla { Enter, Esc, Backspace, Cima }

        private static bool Apertou(Tecla tecla)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            Keyboard k = Keyboard.current;
            if (k == null) return false;
            switch (tecla)
            {
                case Tecla.Enter: return k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame;
                case Tecla.Esc: return k.escapeKey.wasPressedThisFrame;
                case Tecla.Backspace: return k.backspaceKey.wasPressedThisFrame;
                default: return k.upArrowKey.wasPressedThisFrame;
            }
#else
            switch (tecla)
            {
                case Tecla.Enter: return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
                case Tecla.Esc: return Input.GetKeyDown(KeyCode.Escape);
                case Tecla.Backspace: return Input.GetKeyDown(KeyCode.Backspace);
                default: return Input.GetKeyDown(KeyCode.UpArrow);
            }
#endif
        }

        private static bool Segurando(Tecla tecla)
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            Keyboard k = Keyboard.current;
            return k != null && tecla == Tecla.Backspace && k.backspaceKey.isPressed;
#else
            return tecla == Tecla.Backspace && Input.GetKey(KeyCode.Backspace);
#endif
        }
    }
}
