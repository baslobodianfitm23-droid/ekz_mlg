using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject settingsPanel;   // сам SettingsPanel

    [Header("UI Elements")]
    public Slider musicSlider;         // слайдер громкости
    public Text volumeValueText;       // текст "75%" (опционально, можно null)

    void Start()
    {
        // Закрываем панель при старте
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // Устанавливаем слайдер на сохранённое значение
        if (musicSlider != null && AudioManager.Instance != null)
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;
            musicSlider.value = AudioManager.Instance.GetVolume();
            musicSlider.onValueChanged.AddListener(OnSliderChanged);
            UpdateVolumeText(musicSlider.value);
        }
    }

    // Кнопка Settings вызывает этот метод
    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    // Кнопка Close вызывает этот метод
    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        PlayerPrefs.Save();
    }

    void OnSliderChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetVolume(value);
        UpdateVolumeText(value);
    }

    void UpdateVolumeText(float value)
    {
        if (volumeValueText != null)
            volumeValueText.text = Mathf.RoundToInt(value * 100) + "%";
    }
}