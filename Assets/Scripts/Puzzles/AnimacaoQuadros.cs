using UnityEngine;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>Animação simples por quadros num SpriteRenderer (ex.: água da torneira).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class AnimacaoQuadros : MonoBehaviour
    {
        public Sprite[] quadros;
        [Min(0.1f)] public float quadrosPorSegundo = 10f;

        private SpriteRenderer render;

        private void Awake() { render = GetComponent<SpriteRenderer>(); }

        private void Update()
        {
            if (quadros == null || quadros.Length == 0) return;
            int i = Mathf.FloorToInt(Time.unscaledTime * quadrosPorSegundo) % quadros.Length;
            render.sprite = quadros[i];
        }
    }
}
