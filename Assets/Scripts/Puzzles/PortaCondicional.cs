using UnityEngine;
using ProtocoloBiblioteca.Itens;
using ProtocoloBiblioteca.Transicao;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Deixa uma PortaTransicao fechada até um fragmento ser restaurado (ex.: Arquivo Zero só abre com energia).
    /// Enquanto fechada, a porta mostra "[E] rótulo" e um aviso em vez de trocar de cena.
    /// Fica no mesmo objeto da PortaTransicao.
    /// </summary>
    [RequireComponent(typeof(PortaTransicao))]
    public class PortaCondicional : MonoBehaviour
    {
        public string fragmentoNecessario = "energia";
        public string rotuloFechada = "Porta do Arquivo Zero";
        [TextArea(1, 3)] public string avisoFechada = "A porta não abre. O leitor de crachá ao lado está apagado, sem energia.";

        private PortaTransicao porta;
        private Collider2D area;
        private PontoPuzzle ponto;

        private bool Liberada => string.IsNullOrEmpty(fragmentoNecessario) || EstadoPuzzles.Restaurado(fragmentoNecessario);

        private void Awake()
        {
            porta = GetComponent<PortaTransicao>();
            area = GetComponent<Collider2D>();
        }

        private void Start()
        {
            GameObject go = new GameObject("Aviso da porta");
            go.transform.SetParent(transform, false);
            ponto = go.AddComponent<PontoPuzzle>();
            ponto.rotulo = rotuloFechada;
            ponto.alcance = 0.9f;
            ponto.Interagiu += () => Inventario.MostrarAviso(avisoFechada);
            EstadoPuzzles.FragmentoRestaurado += AoRestaurar;
            Aplicar();
        }

        private void OnDestroy() { EstadoPuzzles.FragmentoRestaurado -= AoRestaurar; }

        private void AoRestaurar(string _) { Aplicar(); }

        private void Aplicar()
        {
            bool livre = Liberada;
            porta.enabled = livre;
            if (area != null) area.enabled = livre;
            if (ponto != null) ponto.gameObject.SetActive(!livre);
        }
    }
}
