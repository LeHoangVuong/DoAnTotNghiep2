using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class soundtoggle : MonoBehaviour
{
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] GameObject panelSetting;
    [SerializeField] GameObject buttonOn;
    [SerializeField] GameObject buttonOff;

    private bool isSoundOn;
    void Start()
    {
        isSoundOn = PlayerPrefs.GetInt("SoundOn", 1) == 1;
        ApplyVolume();
        UpdateButtonUI();
    }

    public void OpenSettingPanel()
    {
        panelSetting.SetActive(true);
    }

    public void CloseSettingPanel()
    {
        panelSetting.SetActive(false);
    }

    public void TurnOnSound()
    {
        isSoundOn = true;
        ApplyVolume();
        UpdateButtonUI();
        PlayerPrefs.SetInt("SoundOn", 1);
    }

    public void TurnOffSound()
    {
        isSoundOn = false;
        ApplyVolume();
        UpdateButtonUI();
        PlayerPrefs.SetInt("SoundOn", 0);
    }

    private void ApplyVolume()
    {
        audioMixer.SetFloat("MusicVolume", isSoundOn ? 0f : -80f);
        audioMixer.SetFloat("SFXVolume", isSoundOn ? 0f : -80f);
    }

    private void UpdateButtonUI()
    {
        buttonOn.SetActive(!isSoundOn);
        buttonOff.SetActive(isSoundOn);
    }
}