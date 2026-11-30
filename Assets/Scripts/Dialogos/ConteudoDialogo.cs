using System;
using UnityEngine;

namespace ProtocoloBiblioteca.Dialogos
{
    [Serializable]
    public class Fala
    {
        public string personagem = "Paulo";
        [TextArea(2, 5)] public string texto;
        public bool pensamento;
    }

    [Serializable]
    public class Conversa
    {
        public string id;
        public Fala[] falas;
    }

    [Serializable]
    public class Roteiro
    {
        public Conversa[] conversas;

        public Conversa Encontrar(string id)
        {
            if (conversas != null)
                foreach (Conversa conversa in conversas)
                    if (conversa.id == id) return conversa;
            return null;
        }
    }

    /// <summary>Progresso da tentativa atual; portas não reiniciam o roteiro.</summary>
    public static class EstadoNarrativo
    {
        public static bool Acordou { get; set; }
        public static bool ConheceuBia { get; set; }
        public static bool LeuAviso { get; set; }
        public static int Fragmentos { get; private set; }
        public static string Objetivo { get; set; } = "Procurar uma saída da biblioteca.";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void NovaPartida()
        {
            Acordou = ConheceuBia = LeuAviso = false;
            Fragmentos = 0;
            Objetivo = "Procurar uma saída da biblioteca.";
            ProtocoloBiblioteca.Itens.Inventario.Limpar();
            ProtocoloBiblioteca.Puzzles.EstadoPuzzles.NovaPartida();
        }

        // O sistema de puzzles do grupo pode chamar este método ao restaurar um registro.
        // Esta entrega não concede fragmentos por conversar ou examinar decoração.
        public static void DefinirFragmentos(int quantidade)
        {
            Fragmentos = Mathf.Clamp(quantidade, 0, 5);
        }
    }
}
