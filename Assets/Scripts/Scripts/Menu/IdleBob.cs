using UnityEngine;

namespace ProtocoloBiblioteca.Menu
{
    /// <summary>Faz um elemento de UI flutuar suavemente (usado no personagem do menu).</summary>
    public class IdleBob : MonoBehaviour
    {
        [SerializeField] private float amplitude = 8f;
        [SerializeField] private float speed = 2f;

        private RectTransform rt;
        private Vector2 start;

        private void Awake()
        {
            rt = (RectTransform)transform;
            start = rt.anchoredPosition;
        }

        private void Update()
        {
            rt.anchoredPosition = start + Vector2.up * (Mathf.Sin(Time.unscaledTime * speed) * amplitude);
        }
    }
}
