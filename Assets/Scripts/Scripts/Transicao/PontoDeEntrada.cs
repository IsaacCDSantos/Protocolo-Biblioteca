using UnityEngine;

namespace ProtocoloBiblioteca.Transicao
{
    /// <summary>
    /// Marca o ponto onde o personagem aparece ao chegar nesta cena.
    /// A posição do objeto é a posição do Transform do personagem (centro do sprite).
    /// O id deve coincidir com o "idPontoDestino" da PortaTransicao que leva até aqui.
    /// </summary>
    public class PontoDeEntrada : MonoBehaviour
    {
        [SerializeField] private string id;

        public string Id => id;

        public static PontoDeEntrada Encontrar(string idProcurado)
        {
            PontoDeEntrada[] pontos = FindObjectsByType<PontoDeEntrada>(FindObjectsSortMode.None);
            for (int i = 0; i < pontos.Length; i++)
            {
                if (pontos[i].id == idProcurado) return pontos[i];
            }
            return null;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.9f);
            Gizmos.DrawWireSphere(transform.position, 0.25f);
            Gizmos.DrawLine(transform.position + Vector3.left * 0.4f, transform.position + Vector3.right * 0.4f);
            Gizmos.DrawLine(transform.position + Vector3.down * 0.4f, transform.position + Vector3.up * 0.4f);
        }
    }
}
