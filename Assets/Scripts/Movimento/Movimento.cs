using UnityEngine;
using ProtocoloBiblioteca.Dialogos;
using ProtocoloBiblioteca.Mapa;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

public class Movimento : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    [SerializeField] private float velocidade = 5f;

    private Vector2 moveInput; 
    private Rigidbody2D rb; 
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // Hash de otimização para a variável do Animator
    private readonly int movendoHash = Animator.StringToHash("Movendo");

    private void Awake() 
    {
        rb = GetComponent<Rigidbody2D>(); 
        if (rb != null)
        {
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        }
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (SistemaDialogo.Ocupado || HUDMapa.Aberto)
        {
            moveInput = Vector2.zero;
            if (rb != null) rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetBool(movendoHash, false);
            return;
        }
        float moveX = 0f;
        float moveY = 0f;

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        // Leitura via novo Input System
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX += 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveY += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveY -= 1f;
        }
#else
        // Leitura via Input Manager tradicional
        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");
#endif

        // Normaliza o vetor para impedir que a velocidade diagonal seja mais rápida
        moveInput = new Vector2(moveX, moveY).normalized;

        // Controle de Espelhamento (Flip X):
        // Como o sprite padrão olha para a direita, ao mover para a esquerda (X negativo) o flipX vira true.
        if (spriteRenderer != null)
        {
            if (moveInput.x < 0f)
            {
                spriteRenderer.flipX = true;  // Esquerda (Inverte)
            }
            else if (moveInput.x > 0f)
            {
                spriteRenderer.flipX = false; // Direita (Padrão)
            }
        }

        // Atualiza a animação: verifica se está se movendo em qualquer uma das direções (X ou Y)
        bool estaMovendo = moveInput.sqrMagnitude > 0f;

        if (animator != null)
        {
            animator.SetBool(movendoHash, estaMovendo);
        }
    }

    private void FixedUpdate() 
    {
        // Aplica a velocidade nos eixos X e Y simultaneamente
        if (rb == null) return;
        rb.linearVelocity = SistemaDialogo.Ocupado || HUDMapa.Aberto ? Vector2.zero : moveInput * velocidade;
    }
}
