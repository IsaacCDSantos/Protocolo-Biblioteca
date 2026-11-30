using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Itens;

namespace ProtocoloBiblioteca.Puzzles
{
    [Serializable]
    public class VagaDevolucao
    {
        [Tooltip("Código que a BIA mostra na lista (pode estar corrompido).")]
        public string codigoExibido = "000.0 XXX";
        [Tooltip("Id do livro certo para esta vaga.")]
        public string livroCerto = "livro_";
        [Tooltip("Desmarcado = registro corrompido: o sistema aceita qualquer livro e o jogador precisa conferir sozinho.")]
        public bool verificavel = true;
    }

    /// <summary>
    /// PUZZLE 3 – ORDEM (Acervo Geral). Com o índice restaurado, a BIA lista os livros devolvidos fora do lugar.
    /// O jogador procura os livros pelo Acervo (ItemColetavel, vão para o inventário) e os grava nas vagas do
    /// sistema de devolução. O índice confere todas as vagas menos a última, cujo registro está corrompido:
    /// a BIA sugere o código errado e a ficha de empréstimo da Estante 02 mostra o certo.
    /// Com tudo gravado, as iniciais dos títulos, de cima para baixo, formam a chave (VOLTS).
    /// </summary>
    public class PuzzleDevolucao : MonoBehaviour
    {
        [Header("Fragmento")]
        public FragmentoBIA fragmento;
        [Tooltip("O sistema só liga depois deste fragmento.")]
        public string fragmentoNecessario = "indice";

        [Header("Ponto de interação (mesa de leitura)")]
        public PontoPuzzle ponto;
        public string rotulo = "Usar sistema de devolução";

        [Header("Livros (id do item = id do livro)")]
        public string[] idsLivros;
        public string[] titulos;

        [Header("Vagas, na ordem da lista")]
        public VagaDevolucao[] vagas;
        [Min(0f)] public float esperaAposErro = 2f;

        [Header("Textos")]
        public string titulo = "BIA  //  DEVOLUÇÃO AUTOMÁTICA DO ACERVO";
        public string msgOffline = "O sistema de devolução está offline. Ele depende do índice da BIA.";
        public string introducao = "Livros devolvidos fora do lugar nesta noite. Grave cada exemplar na vaga do seu código:";
        public string rodapeNormal = "Setas ↑↓: vaga     Setas ←→: escolher livro     Enter: gravar / retirar     Esc: sair";
        public string rodapeCompleto = "T: abrir terminal da BIA     Enter: retirar livro     Esc: sair";

        private readonly string[] gravados = new string[16];
        private GameObject janela;
        private TextMeshProUGUI tTitulo, tCorpo, tRodape;
        private int vagaSelecionada, opcao;
        private string mensagem = "";
        private float bloqueadoAte;
        private bool aberta;

        private string Chave(int i) => "acervo/vaga" + i;

        private void Start()
        {
            if (ponto != null) { ponto.rotulo = rotulo; ponto.Interagiu += Abrir; }
            for (int i = 0; i < vagas.Length; i++) gravados[i] = Gravado(i);
        }

        private void OnDestroy()
        {
            if (ponto != null) ponto.Interagiu -= Abrir;
            if (aberta) EstadoPuzzles.Soltar();
        }

        // O que está gravado na vaga fica guardado nas marcas, para sobreviver às trocas de cena.
        private string Gravado(int i)
        {
            foreach (string id in idsLivros) if (EstadoPuzzles.Marcado(Chave(i) + "=" + id)) return id;
            return null;
        }

        private void Gravar(int i, string id)
        {
            string antigo = gravados[i];
            if (antigo != null) EstadoPuzzles.Desmarcar(Chave(i) + "=" + antigo);
            gravados[i] = id;
            if (id != null) EstadoPuzzles.Marcar(Chave(i) + "=" + id);
        }

        // ---------------------------------------------------------------- abrir / fechar

        private void Abrir()
        {
            if (aberta) return;
            if (!string.IsNullOrEmpty(fragmentoNecessario) && !EstadoPuzzles.Restaurado(fragmentoNecessario))
            {
                Inventario.MostrarAviso(msgOffline);
                return;
            }
            if (janela == null) janela = UIPuzzle.Janela("TelaDevolucao", new Vector2(1000f, 560f), out tTitulo, out tCorpo, out tRodape);
            janela.SetActive(true);
            aberta = true;
            EstadoPuzzles.Travar();
            mensagem = "";
            opcao = 0;
            Redesenhar();
        }

        private void Fechar()
        {
            if (!aberta) return;
            aberta = false;
            janela.SetActive(false);
            EstadoPuzzles.Soltar();
        }

        // ---------------------------------------------------------------- lógica

        private bool Completo
        {
            get
            {
                for (int i = 0; i < vagas.Length; i++) if (gravados[i] == null) return false;
                return true;
            }
        }

        private List<string> LivrosNaMao()
        {
            List<string> lista = new List<string>();
            foreach (string id in idsLivros) if (Inventario.Tem(id)) lista.Add(id);
            return lista;
        }

        private string TituloDe(string id)
        {
            for (int i = 0; i < idsLivros.Length; i++) if (idsLivros[i] == id) return i < titulos.Length ? titulos[i] : id;
            return id;
        }

        private void Update()
        {
            if (!aberta) return;
            if (TerminalBIA.Aberto) return;

            if (UIPuzzle.Apertou(TeclaPuzzle.Esc)) { Fechar(); return; }
            if (Time.unscaledTime < bloqueadoAte) return;

            bool restaurado = fragmento != null && EstadoPuzzles.Restaurado(fragmento.nome);
            if (Completo && !restaurado && UIPuzzle.Apertou(TeclaPuzzle.T))
            {
                TerminalBIA.Abrir(fragmento, aoRestaurar: Redesenhar, aoFechar: Redesenhar);
                return;
            }

            if (UIPuzzle.Apertou(TeclaPuzzle.Cima)) { vagaSelecionada = (vagaSelecionada + vagas.Length - 1) % vagas.Length; opcao = 0; mensagem = ""; Redesenhar(); }
            if (UIPuzzle.Apertou(TeclaPuzzle.Baixo)) { vagaSelecionada = (vagaSelecionada + 1) % vagas.Length; opcao = 0; mensagem = ""; Redesenhar(); }

            List<string> mao = LivrosNaMao();
            if (mao.Count > 0)
            {
                if (UIPuzzle.Apertou(TeclaPuzzle.Esquerda)) { opcao = (opcao + mao.Count - 1) % mao.Count; Redesenhar(); }
                if (UIPuzzle.Apertou(TeclaPuzzle.Direita)) { opcao = (opcao + 1) % mao.Count; Redesenhar(); }
            }

            if (UIPuzzle.Apertou(TeclaPuzzle.Enter) && !restaurado) Confirmar(mao);
        }

        private void Confirmar(List<string> mao)
        {
            int i = vagaSelecionada;
            VagaDevolucao vaga = vagas[i];

            // Vaga já preenchida: Enter devolve o livro para a mão.
            if (gravados[i] != null)
            {
                string id = gravados[i];
                Gravar(i, null);
                Inventario.Adicionar(new Item(id, NomeItem(id)));
                mensagem = "Livro retirado da vaga " + (i + 1) + ".";
                Redesenhar();
                return;
            }

            if (mao.Count == 0) { mensagem = UIPuzzle.Cor(new Color32(255, 224, 122, 255), "Você não está carregando nenhum livro do Acervo."); Redesenhar(); return; }
            string escolhido = mao[Mathf.Clamp(opcao, 0, mao.Count - 1)];

            if (vaga.verificavel && escolhido != vaga.livroCerto)
            {
                mensagem = UIPuzzle.Cor(new Color32(255, 138, 128, 255), "Verificando... o código de \"" + TituloDe(escolhido) + "\" não confere com a vaga " + (i + 1) + ".");
                bloqueadoAte = Time.unscaledTime + esperaAposErro;
                Redesenhar();
                return;
            }

            Inventario.Remover(escolhido);
            Gravar(i, escolhido);
            opcao = 0;
            mensagem = vaga.verificavel
                ? UIPuzzle.Cor(new Color32(127, 255, 160, 255), "Vaga " + (i + 1) + " conferida com o índice.")
                : UIPuzzle.Cor(new Color32(255, 224, 122, 255), "Vaga " + (i + 1) + " gravada SEM conferência: o registro desta vaga está corrompido.");
            if (Completo) mensagem += "\n" + UIPuzzle.Cor(UIPuzzle.CorTitulo, "Lista completa. A BIA pede a assinatura da devolução: as iniciais dos títulos, de cima para baixo.");
            Redesenhar();
        }

        private string NomeItem(string id)
        {
            foreach (ItemColetavel item in Resources.FindObjectsOfTypeAll<ItemColetavel>())
                if (item != null && item.itemId == id) return item.nomeItem;
            return TituloDe(id);
        }

        // ---------------------------------------------------------------- desenho

        private void Redesenhar()
        {
            if (janela == null) return;
            bool restaurado = fragmento != null && EstadoPuzzles.Restaurado(fragmento.nome);
            tTitulo.text = titulo;
            List<string> mao = LivrosNaMao();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(introducao).AppendLine();
            for (int i = 0; i < vagas.Length; i++)
            {
                VagaDevolucao v = vagas[i];
                bool sel = i == vagaSelecionada;
                string seta = sel ? UIPuzzle.Cor(UIPuzzle.CorTitulo, "> ") : "   ";
                string codigo = v.verificavel ? v.codigoExibido : UIPuzzle.Cor(new Color32(255, 138, 128, 255), v.codigoExibido + "  [corrompido]");
                string conteudo;
                if (gravados[i] != null)
                {
                    string t = TituloDe(gravados[i]);
                    string inicial = Completo ? "<b>" + UIPuzzle.Cor(new Color32(255, 217, 89, 255), t.Substring(0, 1)) + "</b>" + t.Substring(1) : t;
                    conteudo = "[ " + inicial + " ]";
                }
                else if (sel && mao.Count > 0 && !restaurado)
                    conteudo = UIPuzzle.Cor(UIPuzzle.CorTitulo, "<  " + TituloDe(mao[Mathf.Clamp(opcao, 0, mao.Count - 1)]) + "  >");
                else conteudo = UIPuzzle.Cor(UIPuzzle.CorRodape, "[ vazio ]");
                sb.AppendLine(seta + (i + 1) + ".   " + codigo + "      " + conteudo);
            }
            sb.AppendLine();
            if (restaurado) sb.AppendLine(UIPuzzle.Cor(new Color32(255, 217, 89, 255), "Fragmento ORDEM restaurado. O Acervo está em ordem de novo."));
            else if (!string.IsNullOrEmpty(mensagem)) sb.AppendLine(mensagem);
            else sb.AppendLine(UIPuzzle.Cor(UIPuzzle.CorRodape, "Livros na mão: " + mao.Count));
            tCorpo.text = sb.ToString();
            tRodape.text = Completo && !restaurado ? rodapeCompleto : rodapeNormal;
        }
    }
}
