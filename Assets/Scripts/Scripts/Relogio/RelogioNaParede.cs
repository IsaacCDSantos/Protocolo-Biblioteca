using UnityEngine;

/// <summary>
/// Relógio decorativo da coluna da biblioteca. O mostrador é um sprite já desenhado em perspectiva
/// (acompanhando a diagonal da parede); aqui os ponteiros giram conforme o TempoDoJogo e são
/// "achatados" com a mesma perspectiva, para não parecerem retos sobre uma parede inclinada.
/// </summary>
public class RelogioNaParede : MonoBehaviour
{
    [SerializeField] private Transform ponteiroHora;
    [SerializeField] private Transform ponteiroMinuto;
    [Tooltip("Largura da parede em perspectiva (1 = de frente). Igual ao usado para gerar o mostrador")]
    [SerializeField, Range(0.3f, 1f)] private float larguraDoPlano = 0.85f;
    [Tooltip("Quanto a parede sobe para a direita (unidades de altura por unidade de largura)")]
    [SerializeField] private float inclinacao = 0.28f;
    [SerializeField, Min(0.1f)] private float espessura = 1.6f;

    private void LateUpdate()
    {
        float m = TempoDoJogo.HorarioExato;
        Aplicar(ponteiroHora, (m % 720f) * 0.5f);
        Aplicar(ponteiroMinuto, (m % 60f) * 6f);
    }

    private void Aplicar(Transform ponteiro, float graus)
    {
        if (ponteiro == null) return;
        float r = graus * Mathf.Deg2Rad;
        // direção do ponteiro no plano da parede, projetada na tela
        Vector2 dir = new Vector2(larguraDoPlano * Mathf.Sin(r),
                                  larguraDoPlano * inclinacao * Mathf.Sin(r) + Mathf.Cos(r));
        ponteiro.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-dir.x, dir.y) * Mathf.Rad2Deg);
        ponteiro.localScale = new Vector3(espessura, dir.magnitude, 1f);
    }
}
