using UnityEngine;
using ProtocoloBiblioteca.Transicao;

namespace ProtocoloBiblioteca.Dialogos
{
    /// <summary>Um ponto de interesse do fundo, sem exigir collider ou NPC novo.</summary>
    public class InteracaoNarrativa : MonoBehaviour
    {
        public string conversaId;
        public string rotulo = "Examinar";
        [Min(0.1f)] public float alcance = 1.4f;
        public bool terminalBia;

        private void OnDisable() { GerenciadorDeTransicao.EsconderPrompt(this); }

        public void Interagir(SistemaDialogo sistema)
        {
            RelogioVisao relogio = GetComponent<RelogioVisao>();
            if (relogio != null) { relogio.Entrar(); return; }
            ProtocoloBiblioteca.Puzzles.SaidaFinal saida = GetComponent<ProtocoloBiblioteca.Puzzles.SaidaFinal>();
            if (saida != null && saida.Liberada) { saida.Sair(); return; }
            if (terminalBia) { sistema.ConversarComBia(transform); return; }
            sistema.Iniciar(conversaId, transform, () =>
            {
                if (conversaId == "aviso") EstadoNarrativo.LeuAviso = true;
            });
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.4f, 0.85f, 1f, 0.7f);
            Gizmos.DrawWireSphere(transform.position, alcance);
        }
    }
}
