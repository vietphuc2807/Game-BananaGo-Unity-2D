using UnityEngine;
using UnityEngine.UI;

public class PopupSetting : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;

    private void Start()
    {
        // Load giá trị đã lưu
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

        // Gán sự kiện
        musicSlider.onValueChanged.AddListener(OnMusicChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXChanged);

        // Cập nhật ngay
        OnMusicChanged(musicSlider.value);
        OnSFXChanged(sfxSlider.value);
    }

    public void OnMusicChanged(float value)
    {
        SoundManager.Instance.SetMusicVolume(value);
    }

    public void OnSFXChanged(float value)
    {
        SoundManager.Instance.SetSFXVolume(value);
    }

    public void ClosePopup()
    {
        gameObject.SetActive(false);
    }
}
