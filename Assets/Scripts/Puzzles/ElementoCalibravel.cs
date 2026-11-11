using UnityEngine;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Objeto do banheiro que o jogador alterna com E (placa, cabine, torneira...).
    /// Fora do modo câmera mostra o estado real; dentro da câmera mostra o estado GRAVADO.
    /// O puzzle fica resolvido quando o estado real de todos for igual ao gravado.
    /// Quem lê o E é o PuzzleCalibracao, para só um objeto responder por vez.
    /// </summary>
    public class ElementoCalibravel : MonoBehaviour
    {
        [Tooltip("Visual de cada estado. Um item vazio = nada por cima do fundo (o que já está pintado).")]
        public GameObject[] visuaisPorEstado = new GameObject[2];
        [Tooltip("Onde o jogador precisa estar para interagir em cada estado. Vazio = este objeto.")]
        public Transform[] pontosPorEstado = new Transform[0];
        [Tooltip("Texto da indicação [E] em cada estado.")]
        public string[] rotulosPorEstado = { "Mexer", "Mexer" };
        [Min(0.1f)] public float alcance = 0.6f;

        [Header("Estados")]
        [Tooltip("Como está no banheiro quando a cena começa.")]
        public int estadoInicial = 0;
        [Tooltip("Como aparece na gravação da câmera (o estado certo). Igual ao inicial = objeto que já está certo (isca).")]
        public int estadoGravado = 0;
        [Tooltip("Número da câmera que mostra a gravação.")]
        [Min(1)] public int numeroCamera = 2;

        public int Estado { get; private set; }
        public int Quantidade => Mathf.Max(2, visuaisPorEstado != null ? visuaisPorEstado.Length : 0);
        public bool Certo => Estado == estadoGravado;

        public Vector3 PontoAtual
        {
            get
            {
                if (pontosPorEstado != null && Estado < pontosPorEstado.Length && pontosPorEstado[Estado] != null)
                    return pontosPorEstado[Estado].position;
                return transform.position;
            }
        }

        public string RotuloAtual =>
            rotulosPorEstado != null && Estado < rotulosPorEstado.Length && !string.IsNullOrEmpty(rotulosPorEstado[Estado])
                ? rotulosPorEstado[Estado] : "Mexer";

        private void Awake() { Estado = Mathf.Clamp(estadoInicial, 0, Quantidade - 1); }

        private void OnEnable()
        {
            ModoCamera.Mudou += AoMudarCamera;
            AtualizarVisual();
        }

        private void OnDisable() { ModoCamera.Mudou -= AoMudarCamera; }

        private void AoMudarCamera(bool ativo) { AtualizarVisual(); }

        public void Alternar()
        {
            Estado = (Estado + 1) % Quantidade;
            AtualizarVisual();
        }

        public void DefinirEstado(int estado)
        {
            Estado = Mathf.Clamp(estado, 0, Quantidade - 1);
            AtualizarVisual();
        }

        public void AtualizarVisual()
        {
            bool naCamera = ModoCamera.Ativo && ModoCamera.CameraAtual == numeroCamera;
            int mostrar = naCamera ? estadoGravado : Estado;
            if (visuaisPorEstado == null) return;
            for (int i = 0; i < visuaisPorEstado.Length; i++)
                if (visuaisPorEstado[i] != null) visuaisPorEstado[i].SetActive(i == mostrar);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.6f, 0.2f, 0.8f);
            if (pontosPorEstado != null && pontosPorEstado.Length > 0)
            {
                foreach (Transform p in pontosPorEstado) if (p != null) Gizmos.DrawWireSphere(p.position, alcance);
            }
            else Gizmos.DrawWireSphere(transform.position, alcance);
        }
    }
}
