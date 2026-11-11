using UnityEngine;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Transicao;

namespace ProtocoloBiblioteca.Itens
{
    /// <summary>
    /// Porta (ou grade, armário, cofre...) que só abre se o jogador tiver um item no Inventario.
    /// Fechada: o Collider2D sólido bloqueia a passagem. Aberta: o collider é desligado e o sprite troca.
    /// Opcional: ao abrir, ativa outro objeto (ex.: uma PortaTransicao que estava desativada).
    /// </summary>
    public class PortaTrancada : MonoBehaviour
    {
        [Header("Requisito")]
        public string itemNecessario = "chave_sala";
        [Tooltip("Remove o item do inventário ao usar (a chave fica na porta).")]
        public bool consumirItem = true;

        [Header("Interação")]
        [Min(0.1f)] public float alcance = 1.5f;
        public string textoPrompt = "[E] Abrir porta";
        public string mensagemTrancada = "Está trancada. Preciso de uma chave.";
        public string mensagemAberta = "A porta foi destrancada!";

        [Header("Ao abrir")]
        public Sprite spriteAberta;
        [Tooltip("Objeto ativado quando a porta abre (ex.: uma PortaTransicao desativada).")]
        public GameObject ativarAoAbrir;

        private Transform jogador;
        private SpriteRenderer sr;
        private bool aberta;

        private string ChaveEstado => gameObject.scene.name + "/porta/" + name;

        public bool Aberta => aberta;

        private void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite == null) sr.sprite = SpritesProvisorios.PortaFechada();
            if (ativarAoAbrir != null) ativarAoAbrir.SetActive(false);

            if (Inventario.Marcado(ChaveEstado)) Abrir(false); // já tinha sido aberta antes
        }

        private void Update()
        {
            if (aberta) return;

            if (jogador == null)
            {
                Movimento mov = FindAnyObjectByType<Movimento>();
                if (mov == null) return;
                jogador = mov.transform;
            }

            bool perto = Vector2.Distance(jogador.position, transform.position) <= alcance;
            if (!perto || SistemaDialogo.Ocupado || GerenciadorDeTransicao.Ocupado)
            {
                GerenciadorDeTransicao.EsconderPrompt(this);
                return;
            }

            GerenciadorDeTransicao.MostrarPrompt(this, textoPrompt, jogador);
            if (!EntradaDialogo.ConsumirE()) return;

            if (Inventario.Tem(itemNecessario))
            {
                if (consumirItem) Inventario.Remover(itemNecessario);
                Abrir(true);
            }
            else
            {
                Inventario.MostrarAviso(mensagemTrancada);
            }
        }

        private void Abrir(bool avisar)
        {
            aberta = true;
            Inventario.Marcar(ChaveEstado);
            GerenciadorDeTransicao.EsconderPrompt(this);

            foreach (Collider2D c in GetComponents<Collider2D>())
                if (!c.isTrigger) c.enabled = false;

            if (sr != null) sr.sprite = spriteAberta != null ? spriteAberta : SpritesProvisorios.PortaAberta();
            if (ativarAoAbrir != null) ativarAoAbrir.SetActive(true);
            if (avisar) Inventario.MostrarAviso(mensagemAberta);
        }

        private void OnDisable()
        {
            GerenciadorDeTransicao.EsconderPrompt(this);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.45f, 0.3f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, alcance);
        }
    }
}
