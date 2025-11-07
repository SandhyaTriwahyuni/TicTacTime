using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public AudioMixer AudioMixer;
    public Slider MusicSlider;
    public Slider SfxSlider;

    private void Start()
    {
        LoadVolume();
        Time.timeScale = 1;

        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayMusic("BGM");

        // Pastikan slider memanggil SaveVolume setiap berubah
        MusicSlider.onValueChanged.AddListener(UpdateMusicVolume);
        SfxSlider.onValueChanged.AddListener(UpdateSoundVolume);
    }

    public void UpdateMusicVolume(float volume)
    {
        AudioMixer.SetFloat("MusicVol", volume);
        SaveVolume();
    }

    public void UpdateSoundVolume(float volume)
    {
        AudioMixer.SetFloat("SFXVol", volume);
        SaveVolume();
    }

    public void SaveVolume()
    {
        AudioMixer.GetFloat("MusicVol", out float musicVolume);
        PlayerPrefs.SetFloat("MusicVol", musicVolume);

        AudioMixer.GetFloat("SFXVol", out float sfxVolume);
        PlayerPrefs.SetFloat("SFXVol", sfxVolume);

        PlayerPrefs.Save();
    }

    public void LoadVolume()
    {
        float musicVolume = PlayerPrefs.GetFloat("MusicVol", 0f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVol", 0f);

        MusicSlider.value = musicVolume;
        SfxSlider.value = sfxVolume;

        // Langsung set AudioMixer biar volume aktif
        AudioMixer.SetFloat("MusicVol", musicVolume);
        AudioMixer.SetFloat("SFXVol", sfxVolume);
    }
}
