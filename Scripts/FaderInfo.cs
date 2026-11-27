using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


[System.Serializable]
public class FaderInfo : MonoBehaviour
{
    public static float gainValue = 30;

    public Text faderVolumeText;

    public int faderNumber;

    public AudioMixer masterMixer;

    public AudioSource faderAudio;

    public bool isMute;

    public string channelOnMixer;

    public void UpdateSliderVolume(float slidervalue)
    {
        Debug.Log(faderNumber);
        if (faderAudio.clip != null && isMute == false)
        {
            Debug.Log(slidervalue);
            masterMixer.SetFloat(channelOnMixer, ValueConverter.Remap(slidervalue, 17, 133, (-80 + gainValue), (0 + gainValue)));
            faderVolumeText.text = $"{Math.Floor(ValueConverter.Remap(slidervalue, 17, 133, (-80 + gainValue), (0 + gainValue)))}";
        }
    }

    public void UpdateSliderText(float slidervalue)
    {
        Debug.Log("Its working");
        faderVolumeText.text = Convert.ToString(Math.Floor(ValueConverter.Remap(slidervalue, 17, 133, (-80 + gainValue), (0 + gainValue))));
    }
}
