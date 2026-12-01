
using System.Collections.Generic;
using UnityEngine;

namespace ProtocoloBiblioteca.Efeitos
{
    public static class Sons
    {
        private const int QuantidadeDeFontes = 8;
        private const string CaminhoDaBiblioteca = "BibliotecaDeSons";

        private static readonly Dictionary<Som, BibliotecaDeSons.Entrada> mapa =
            new Dictionary<Som, BibliotecaDeSons.Entrada>();

        private static readonly Dictionary<Som, int> ultimoFrame =
            new Dictionary<Som, int>();

        private static readonly HashSet<Som> avisos =
            new HashSet<Som>();

        private static AudioSource[] fontes;
        private static int proxima;
        private static bool bibliotecaCarregada;
        private static bool avisouFaltaDeBiblioteca;

        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reiniciar()
        {
            mapa.Clear();
            ultimoFrame.Clear();
            avisos.Clear();

            fontes = null;
            proxima = 0;
            bibliotecaCarregada = false;
            avisouFaltaDeBiblioteca = false;
        }

        public static void Tocar(Som som, float volume = 1f)
        {
            if (!CarregarBiblioteca())
                return;

            if (!mapa.TryGetValue(som, out BibliotecaDeSons.Entrada entrada))
            {
                AvisarUmaVez(som,
                    $"Som {som} não foi cadastrado na BibliotecaDeSons.");
                return;
            }

            if (entrada.clips == null || entrada.clips.Length == 0)
            {
                AvisarUmaVez(som,
                    $"O som {som} não possui nenhum AudioClip.");
                return;
            }

            if (ultimoFrame.TryGetValue(som, out int frame) &&
                frame == Time.frameCount)
                return;

            AudioClip clip = entrada.clips[
                Random.Range(0, entrada.clips.Length)];

            if (clip == null)
            {
                AvisarUmaVez(som,
                    $"Existe um AudioClip vazio na entrada {som}.");
                return;
            }

            if (!CriarFontes())
                return;

            ultimoFrame[som] = Time.frameCount;

            AudioSource fonte = fontes[proxima];
            proxima = (proxima + 1) % fontes.Length;

            float tomMinimo = Mathf.Min(
                entrada.variacaoDeTom.x,
                entrada.variacaoDeTom.y);

            float tomMaximo = Mathf.Max(
                entrada.variacaoDeTom.x,
                entrada.variacaoDeTom.y);

            fonte.pitch = Random.Range(tomMinimo, tomMaximo);

            float volumeFinal =
                Mathf.Clamp01(entrada.volume) *
                Mathf.Clamp01(volume);

            fonte.PlayOneShot(clip, volumeFinal);

            Debug.Log($"[Sons] Reproduzindo: {som}");
        }

        private static bool CarregarBiblioteca()
        {
            if (bibliotecaCarregada)
                return true;

            BibliotecaDeSons biblioteca =
                Resources.Load<BibliotecaDeSons>(
                    CaminhoDaBiblioteca);

            if (biblioteca == null)
            {
                if (!avisouFaltaDeBiblioteca)
                {
                    Debug.LogError(
                        "[Sons] BibliotecaDeSons não encontrada. " +
                        "Verifique Assets/Resources/BibliotecaDeSons.asset.");

                    avisouFaltaDeBiblioteca = true;
                }

                return false;
            }

            mapa.Clear();

            if (biblioteca.entradas != null)
            {
                foreach (BibliotecaDeSons.Entrada entrada
                    in biblioteca.entradas)
                {
                    if (entrada == null)
                        continue;

                    mapa[entrada.som] = entrada;
                }
            }

            bibliotecaCarregada = true;

            Debug.Log(
                $"[Sons] Biblioteca carregada. Entradas: {mapa.Count}");

            return true;
        }

        private static bool CriarFontes()
        {
            if (fontes != null && fontes.Length > 0 &&
                fontes[0] != null)
                return true;

            GameObject objeto = new GameObject("Sons");
            Object.DontDestroyOnLoad(objeto);

            fontes = new AudioSource[QuantidadeDeFontes];

            for (int i = 0; i < fontes.Length; i++)
            {
                AudioSource fonte =
                    objeto.AddComponent<AudioSource>();

                fonte.playOnAwake = false;
                fonte.spatialBlend = 0f;
                fonte.volume = 1f;
                fonte.pitch = 1f;
                fonte.loop = false;
                fonte.mute = false;
                fonte.enabled = true;

                fontes[i] = fonte;
            }

            return true;
        }

        private static void AvisarUmaVez(Som som, string mensagem)
        {
            if (avisos.Add(som))
                Debug.LogWarning("[Sons] " + mensagem);
        }
    }
}
