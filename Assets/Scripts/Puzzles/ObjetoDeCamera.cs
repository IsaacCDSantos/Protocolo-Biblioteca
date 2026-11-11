using UnityEngine;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Faz um objeto aparecer só no modo câmera (ex.: anotação em tinta invisível, a "imagem gravada"
    /// do banheiro) ou só fora dele. Mexe apenas nos Renderers (sprites e textos); colliders continuam iguais.
    /// </summary>
    public class ObjetoDeCamera : MonoBehaviour
    {
        public enum Quando { SoNaCamera, SoForaDaCamera }

        [Tooltip("SoNaCamera: só aparece no modo câmera. SoForaDaCamera: some quando a câmera liga.")]
        public Quando aparecer = Quando.SoNaCamera;
        [Tooltip("0 = qualquer câmera. Ex.: 3 = só na CAM 03.")]
        [Min(0)] public int somenteCamera = 0;
        [Tooltip("Desmarcado = fica escondido mesmo no modo certo (ex.: a chave só aparece depois da calibração).")]
        public bool liberado = true;

        private Renderer[] renderers;

        private void Awake() { renderers = GetComponentsInChildren<Renderer>(true); }

        private void OnEnable()
        {
            ModoCamera.Mudou += AoMudar;
            Aplicar();
        }

        private void OnDisable() { ModoCamera.Mudou -= AoMudar; }

        private void AoMudar(bool ativo) { Aplicar(); }

        public void Liberar(bool valor)
        {
            liberado = valor;
            Aplicar();
        }

        public void Aplicar()
        {
            if (renderers == null) renderers = GetComponentsInChildren<Renderer>(true);
            bool naCamera = ModoCamera.Ativo && (somenteCamera == 0 || somenteCamera == ModoCamera.CameraAtual);
            bool visivel = liberado && (aparecer == Quando.SoNaCamera ? naCamera : !naCamera);
            foreach (Renderer r in renderers) if (r != null) r.enabled = visivel;
        }
    }
}
