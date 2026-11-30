using UnityEngine;

namespace ProtocoloBiblioteca.Puzzles
{
    /// <summary>
    /// Fica na porta da saída principal (no mesmo objeto da InteracaoNarrativa "saida_fechada").
    /// Depois do núcleo restaurado, o E na porta mostra o final em vez da fala de porta fechada.
    /// </summary>
    public class SaidaFinal : MonoBehaviour
    {
        public bool Liberada => EstadoPuzzles.Marcado(PuzzleCofre.MarcaSaida);

        public void Sair()
        {
            string horario = "pouco antes das 6h";
            if (TempoDoJogo.Instancia != null)
                horario = TempoDoJogo.Instancia.HoraAtual.ToString("0") + "h" + TempoDoJogo.Instancia.MinutoAtual.ToString("00");
            TelaFinal.Mostrar(EstadoPuzzles.Marcado(PuzzleCofre.MarcaPurgada), horario);
        }
    }
}
