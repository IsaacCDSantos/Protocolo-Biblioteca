using UnityEngine;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Transicao;
using ProtocoloBiblioteca.Efeitos;

namespace ProtocoloBiblioteca.Itens
{
    /// <summary>
    /// Objeto que o jogador pode pegar com E. Ao pegar, vai para o Inventario e some da cena.
    /// Usa a mesma indicação "[E] ..." das portas e dos diálogos (GerenciadorDeTransicao).
    /// Não precisa de collider: funciona por distância, igual à InteracaoNarrativa.
    /// </summary>
    public class ItemColetavel : MonoBehaviour
    {
        [Header("Item")]
        public string itemId = "chave_sala";
        public string nomeItem = "Chave da sala";

        [Header("Interação")]
        [Min(0.1f)] public float alcance = 1.2f;
        [Tooltip("Texto da indicação. Vazio = \"Pegar <nome do item>\".")]
        public string rotulo = "";
        [Tooltip("Opcional: id de uma conversa do roteiro.json para tocar ao pegar o item.")]
        public string conversaAoPegar = "";
        [Tooltip("Opcional: ponto de diálogo no mesmo lugar (ex.: a estante). Fica desligado enquanto o item " +
                 "estiver lá e volta a funcionar depois que o item for pego, para os dois \"[E]\" não brigarem.")]
        public InteracaoNarrativa substituir;

        [Header("Visual")]
        public bool flutuar = true;

        private Transform jogador;
        private Vector3 posicaoBase;

        private string ChaveEstado => gameObject.scene.name + "/item/" + name;

        private void Start()
        {
            if (Inventario.Marcado(ChaveEstado))
            {
                Destroy(gameObject); // já foi pego antes (ex.: voltou para esta cena)
                return;
            }

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite == null) sr.sprite = SpritesProvisorios.Chave();
            posicaoBase = transform.position;
            if (substituir != null) substituir.enabled = false;
        }

        private void Update()
        {
            if (flutuar)
                transform.position = posicaoBase + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.06f);

            if (jogador == null)
            {
                Movimento mov = FindAnyObjectByType<Movimento>();
                if (mov == null) return;
                jogador = mov.transform;
            }

            bool perto = Vector2.Distance(jogador.position, posicaoBase) <= alcance;
            if (!perto || SistemaDialogo.Ocupado || GerenciadorDeTransicao.Ocupado)
            {
                GerenciadorDeTransicao.EsconderPrompt(this);
                return;
            }

            string texto = string.IsNullOrEmpty(rotulo) ? "Pegar " + nomeItem : rotulo;
            GerenciadorDeTransicao.MostrarPrompt(this, "[E] " + texto, jogador);
            if (EntradaDialogo.ConsumirE()) Pegar();
        }

        private void Pegar()
        {
            Sons.Tocar(Som.PegarItem);
            Inventario.Adicionar(new Item(itemId, nomeItem));
            Inventario.Marcar(ChaveEstado);
            Inventario.MostrarAviso("Você pegou: " + nomeItem + "   <color=#7FD6FF>[I]</color> para ver");
            GerenciadorDeTransicao.EsconderPrompt(this);
            if (substituir != null) substituir.enabled = true; // a estante volta a ter o diálogo normal

            if (!string.IsNullOrEmpty(conversaAoPegar))
            {
                SistemaDialogo sistema = FindAnyObjectByType<SistemaDialogo>();
                if (sistema != null) sistema.Iniciar(conversaAoPegar, jogador);
            }

            Destroy(gameObject);
        }

        private void OnDisable()
        {
            GerenciadorDeTransicao.EsconderPrompt(this);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(Application.isPlaying ? posicaoBase : transform.position, alcance);
        }
    }
}
