using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProtocoloBiblioteca.Menu
{
    /// <summary>
    /// Configurações do jogo: volume geral, volume da música, mudo e tela cheia.
    /// Tudo é salvo em PlayerPrefs e reaplicado automaticamente ao abrir qualquer cena.
    /// Em outras cenas, leia SettingsMenu.MusicVolume para ajustar a música.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        public const string KeyMaster = "opt_master";
        public const string KeyMusic = "opt_music";
        public const string KeyMute = "opt_mute";
        public const string KeyFullscreen = "opt_fullscreen";

        private const float DefaultMaster = 1f;
        private const float DefaultMusic = 0.8f;

        [Header("Controles")]
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Toggle muteToggle;
        [SerializeField] private Toggle fullscreenToggle;

        [Header("Textos de porcentagem")]
        [SerializeField] private TMP_Text masterValueText;
        [SerializeField] private TMP_Text musicValueText;

        [Header("Música do menu (opcional)")]
        [SerializeField] private AudioSource musicSource;

        public static float MasterVolume => PlayerPrefs.GetFloat(KeyMaster, DefaultMaster);
        public static float MusicVolume => PlayerPrefs.GetFloat(KeyMusic, DefaultMusic);
        public static bool Muted => PlayerPrefs.GetInt(KeyMute, 0) == 1;
        public static bool Fullscreen => PlayerPrefs.GetInt(KeyFullscreen, Screen.fullScreen ? 1 : 0) == 1;

        // Aplica as opções salvas assim que o jogo abre, em qualquer cena.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplySavedOnStartup()
        {
            ApplyAudio();
            if (PlayerPrefs.HasKey(KeyFullscreen))
                Screen.fullScreen = Fullscreen;
        }

        private void Awake()
        {
            LoadIntoUI();

            if (masterSlider != null) masterSlider.onValueChanged.AddListener(OnMasterChanged);
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicChanged);
            if (muteToggle != null) muteToggle.onValueChanged.AddListener(OnMuteChanged);
            if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        }

        private void OnEnable() => LoadIntoUI();

        private void OnDisable() => PlayerPrefs.Save();

        private void LoadIntoUI()
        {
            if (masterSlider != null) masterSlider.SetValueWithoutNotify(MasterVolume);
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(MusicVolume);
            if (muteToggle != null) muteToggle.SetIsOnWithoutNotify(Muted);
            if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(Fullscreen);

            RefreshTexts();
        }

        private void RefreshTexts()
        {
            if (masterValueText != null) masterValueText.text = Mathf.RoundToInt(MasterVolume * 100f) + "%";
            if (musicValueText != null) musicValueText.text = Mathf.RoundToInt(MusicVolume * 100f) + "%";
        }

        // ---------- Callbacks ----------

        private void OnMasterChanged(float value)
        {
            PlayerPrefs.SetFloat(KeyMaster, value);
            ApplyAudio();
            RefreshTexts();
        }

        private void OnMusicChanged(float value)
        {
            PlayerPrefs.SetFloat(KeyMusic, value);
            if (musicSource != null) musicSource.volume = value;
            RefreshTexts();
        }

        private void OnMuteChanged(bool muted)
        {
            PlayerPrefs.SetInt(KeyMute, muted ? 1 : 0);
            ApplyAudio();
        }

        private void OnFullscreenChanged(bool full)
        {
            PlayerPrefs.SetInt(KeyFullscreen, full ? 1 : 0);
            Screen.fullScreen = full;
        }

        /// <summary>Botão "Restaurar padrão".</summary>
        public void ResetToDefaults()
        {
            PlayerPrefs.SetFloat(KeyMaster, DefaultMaster);
            PlayerPrefs.SetFloat(KeyMusic, DefaultMusic);
            PlayerPrefs.SetInt(KeyMute, 0);
            PlayerPrefs.SetInt(KeyFullscreen, 1);

            ApplyAudio();
            Screen.fullScreen = true;
            if (musicSource != null) musicSource.volume = DefaultMusic;

            LoadIntoUI();
        }

        private static void ApplyAudio()
        {
            AudioListener.volume = Muted ? 0f : MasterVolume;
        }
    }
}
