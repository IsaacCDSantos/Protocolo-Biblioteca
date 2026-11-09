using UnityEngine;
using ProtocoloBiblioteca.Mapa;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ProtocoloBiblioteca.Dialogos
{
    public static class EntradaDialogo
    {
        // Compartilhado com as portas: um E só pode executar uma ação por frame.
        private static int frameConsumido = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar() { frameConsumido = -1; }

        public static bool ConsumirE()
        {
            if (HUDMapa.Aberto || frameConsumido == Time.frameCount) return false;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            bool apertou = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
            bool apertou = Input.GetKeyDown(KeyCode.E);
#endif
            if (!apertou) return false;
            frameConsumido = Time.frameCount;
            return true;
        }

        public static int DirecaoEscolha()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (Keyboard.current == null) return 0;
            if (Keyboard.current.upArrowKey.wasPressedThisFrame) return -1;
            if (Keyboard.current.downArrowKey.wasPressedThisFrame) return 1;
#else
            if (Input.GetKeyDown(KeyCode.UpArrow)) return -1;
            if (Input.GetKeyDown(KeyCode.DownArrow)) return 1;
#endif
            return 0;
        }
    }
}
