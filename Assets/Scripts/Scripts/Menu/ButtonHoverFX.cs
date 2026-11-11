using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProtocoloBiblioteca.Menu
{
    /// <summary>
    /// Efeito visual dos botões: cresce um pouco e acende em amarelo (cor de "Interação" do storyboard)
    /// ao passar o mouse ou ao selecionar com teclado/controle.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ButtonHoverFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private float hoverScale = 1.06f;
        [SerializeField] private float speed = 14f;
        [SerializeField] private Color highlightColor = new Color32(255, 217, 102, 255);

        private TMP_Text label;
        private Outline outline;
        private Color baseLabelColor;
        private Color baseOutlineColor;
        private bool active;
        private bool pointerOver;
        private bool selected;

        private void Awake()
        {
            label = GetComponentInChildren<TMP_Text>();
            outline = GetComponent<Outline>();
            if (label != null) baseLabelColor = label.color;
            if (outline != null) baseOutlineColor = outline.effectColor;
        }

        private void OnEnable()
        {
            pointerOver = false;
            selected = false;
            transform.localScale = Vector3.one;
            Apply(false);
        }

        private void Update()
        {
            bool shouldBeActive = pointerOver || selected;
            if (shouldBeActive != active) Apply(shouldBeActive);

            float target = active ? hoverScale : 1f;
            float s = Mathf.Lerp(transform.localScale.x, target, Time.unscaledDeltaTime * speed);
            transform.localScale = new Vector3(s, s, 1f);
        }

        private void Apply(bool on)
        {
            active = on;
            if (label != null) label.color = on ? highlightColor : baseLabelColor;
            if (outline != null) outline.effectColor = on ? highlightColor : baseOutlineColor;
        }

        public void OnPointerEnter(PointerEventData e) => pointerOver = true;
        public void OnPointerExit(PointerEventData e) => pointerOver = false;
        public void OnSelect(BaseEventData e) => selected = true;
        public void OnDeselect(BaseEventData e) => selected = false;
    }
}
