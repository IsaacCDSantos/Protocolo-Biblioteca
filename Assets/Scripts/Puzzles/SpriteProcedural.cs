using UnityEngine;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Desenha um sprite simples em pixel art ao iniciar (livro ou papel), para itens que ainda não têm arte.
    /// Quando o grupo tiver a arte final, basta arrastar o sprite no SpriteRenderer e remover este componente.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteProcedural : MonoBehaviour
    {
        public enum Tipo { Livro, Papel }
        public Tipo tipo = Tipo.Livro;
        public Color cor = new Color32(120, 60, 40, 255);
        [Min(1)] public int ordemNaCamada = 5;

        private void Awake()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr.sprite != null) return;
            sr.sprite = tipo == Tipo.Livro ? UIPuzzle.Livro(cor) : UIPuzzle.Papel();
            sr.sortingOrder = ordemNaCamada;
        }
    }
}
