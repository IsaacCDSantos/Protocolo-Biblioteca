using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace ProtocoloBiblioteca.Menu
{
    /// <summary>
    /// Controla a navegação do menu principal: Jogar, Configurações, Créditos e Sair.
    /// Os botões chamam os métodos públicos (OnPlay, OnSettings, ...).
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Cena do jogo (precisa estar em File > Build Settings)")]
        [SerializeField] private string gameSceneName = "CenaInicial";

        [Header("Painéis")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject creditsPanel;

        [Header("Foco inicial (teclado / controle)")]
        [SerializeField] private GameObject firstSelected;

        [Header("Áudio (opcional: arraste os clipes no Inspector)")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip clickClip;

        [Header("Transição")]
        [SerializeField] private CanvasGroup fadeGroup;
        [SerializeField] private float fadeDuration = 0.6f;

        private bool loading;

        private void Start()
        {
            if (musicSource != null)
                musicSource.volume = SettingsMenu.MusicVolume;

            ShowMain();
            StartCoroutine(Fade(1f, 0f));
        }

        private void Update()
        {
            if (loading) return;

            if (EscapePressed() && mainPanel != null && !mainPanel.activeSelf)
                ShowMain();
        }

        // ---------- Botões ----------

        public void OnPlay()
        {
            if (loading) return;
            PlayClick();

            if (!Application.CanStreamedLevelBeLoaded(gameSceneName))
            {
                Debug.LogError($"[Menu] A cena \"{gameSceneName}\" não está no Build Settings. " +
                               "Abra File > Build Settings e adicione a cena do jogo (ou mude o nome no Inspector).");
                return;
            }

            StartCoroutine(LoadGame());
        }

        public void OnSettings()
        {
            PlayClick();
            Show(settingsPanel);
        }

        public void OnCredits()
        {
            PlayClick();
            Show(creditsPanel);
        }

        public void OnQuit()
        {
            PlayClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void ShowMain()
        {
            Show(mainPanel, firstSelected);
        }

        // ---------- Internos ----------

        private void Show(GameObject panel, GameObject selectOverride = null)
        {
            if (mainPanel != null) mainPanel.SetActive(panel == mainPanel);
            if (settingsPanel != null) settingsPanel.SetActive(panel == settingsPanel);
            if (creditsPanel != null) creditsPanel.SetActive(panel == creditsPanel);

            if (EventSystem.current == null || panel == null) return;

            GameObject target = selectOverride;
            if (target == null)
            {
                Selectable first = panel.GetComponentInChildren<Selectable>();
                if (first != null) target = first.gameObject;
            }
            EventSystem.current.SetSelectedGameObject(target);
        }

        private void PlayClick()
        {
            if (sfxSource != null && clickClip != null)
                sfxSource.PlayOneShot(clickClip);
        }

        private IEnumerator LoadGame()
        {
            loading = true;
            ProtocoloBiblioteca.Dialogos.EstadoNarrativo.NovaPartida();
            yield return Fade(0f, 1f);

            AsyncOperation op = SceneManager.LoadSceneAsync(gameSceneName);
            while (!op.isDone) yield return null;
        }

        private IEnumerator Fade(float from, float to)
        {
            if (fadeGroup == null) yield break;

            fadeGroup.blocksRaycasts = true;
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.unscaledDeltaTime;
                fadeGroup.alpha = Mathf.Lerp(from, to, t / fadeDuration);
                yield return null;
            }
            fadeGroup.alpha = to;
            fadeGroup.blocksRaycasts = to > 0.5f;
        }

        private static bool EscapePressed()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }
    }
}
