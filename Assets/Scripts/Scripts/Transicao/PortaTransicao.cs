using UnityEngine;

namespace ProtocoloBiblioteca.Transicao
{
    /// <summary>
    /// Porta de transição entre cenas. Colocar em um objeto com Collider2D marcado como Trigger.
    /// Quando o personagem (objeto com o script Movimento) entra na área, mostra a indicação;
    /// ao pressionar E, executa fade out, carrega a cena de destino e posiciona o personagem
    /// no PontoDeEntrada de id igual a "idPontoDestino".
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class PortaTransicao : MonoBehaviour
    {
        [Header("Destino")]
        [SerializeField] private string cenaDestino = "SalaBIA";
        [SerializeField] private string idPontoDestino = "BIA_Entrada";

        [Header("Indicação")]
        [SerializeField] private string textoPrompt = "[E] Entrar";

        private Transform jogador;
        public bool JogadorNaArea => jogador != null;

        private void Reset()
        {
            Collider2D area = GetComponent<Collider2D>();
            if (area != null) area.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (jogador != null) return;

            Movimento mov = other.GetComponentInParent<Movimento>();
            if (mov == null) return;

            jogador = mov.transform;
            GerenciadorDeTransicao.MostrarPrompt(this, textoPrompt, jogador);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (jogador == null) return;

            Movimento mov = other.GetComponentInParent<Movimento>();
            if (mov == null || mov.transform != jogador) return;

            Limpar();
        }

        private void OnDisable()
        {
            Limpar();
        }

        private void Update()
        {
            if (jogador == null || GerenciadorDeTransicao.Ocupado) return;
            if (ProtocoloBiblioteca.Dialogos.SistemaDialogo.Ocupado)
            {
                GerenciadorDeTransicao.EsconderPrompt(this);
                return;
            }
            GerenciadorDeTransicao.MostrarPrompt(this, textoPrompt, jogador);

            if (ProtocoloBiblioteca.Dialogos.EntradaDialogo.ConsumirE())
            {
                GerenciadorDeTransicao.IrParaCena(cenaDestino, idPontoDestino);
            }
        }

        private void Limpar()
        {
            if (jogador == null) return;
            jogador = null;
            GerenciadorDeTransicao.EsconderPrompt(this);
        }

    }
}
