using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


  //This class converts a value from one range into another value from another range
public static class ValueConverter
{
    public static float Remap(this float from, float fromMin, float fromMax, float toMin, float toMax)
    {
        var fromAbs = from - fromMin;
        var fromMaxAbs = fromMax - fromMin;

        var normal = fromAbs / fromMaxAbs;

        var toMaxAbs = toMax - toMin;
        var toAbs = toMaxAbs * normal;

        var to = toAbs + toMin;

        return to;
    }
}
namespace BNG
{
    public class MasterControl : MonoBehaviour
    {
        //List of exposed paramters on mixer
        public string[] channelOnMixer = { "Fader1", "Fader2", "Fader3", "Fader4", "Fader5", "Fader6", "Fader7", "Fader8" };

        public AudioMixer masterMixer;

        //Array that contains list of names of each channel placed at the top 
        public Text[] LabelToUpdate;

        //Array that contains list of texts that register volume of each channel placed at the top 
        public Text[] faderVolumeText;

        //Array of FaderInfo class
        public FaderInfo[] fader;

        //Array of Audiosources containing the sounds/songs for each fader channel
        public AudioSource[] channelSignals;

        //Checks if any channel has been soloed
        public bool isSoloActive;

        //the number of the channel that has been soloed from 0-8, -1 represents none
        public int soloChannelValue = -1;

        public bool duringSolo;

        public Slider[] sliderPercentage;

        // Start method, assigns all fader channels their info, used to reduce duplication.
        public void Awake()
        {
            for (int i = 0; i < fader.Length; i++)
            {
                fader[i].faderNumber = i;
                fader[i].masterMixer = masterMixer;
                fader[i].faderAudio = channelSignals[i];
                fader[i].channelOnMixer = channelOnMixer[i];
                fader[i].faderVolumeText = faderVolumeText[i];
            }
        }
        private void Start()
        {
            StartCoroutine(DoCheck());
        }

        //Solo functionality, still testing
        #region Solo
        public void SoloButton(int ChannelNumber)
        {
            if (isSoloActive == false)
            {
                duringSolo = true;

                //Mute all buttons
                for (int i = 0; i <= fader.Length - 1; i++)
                {
                    if (i != ChannelNumber)
                    {
                        SoloMuteButton(i);
                    }
                }
                soloChannelValue = ChannelNumber;
                isSoloActive = true;
            }

            else if (isSoloActive == true && soloChannelValue == ChannelNumber)
            {
                duringSolo = false;
                soloChannelValue = 0;
                //Unmute all Buttons
                for (int i = 0; i <= fader.Length - 1; i++)
                {
                    if (i != ChannelNumber)
                    {
                        SoloUnmuteButton(i);
                    }
                }
                soloChannelValue = -1;
                isSoloActive = false;
            }

            else if (isSoloActive == true && (soloChannelValue != -1 && soloChannelValue != ChannelNumber))
            {
                SoloUnmuteButton(ChannelNumber);

                for (int i = 0; i <= fader.Length - 1; i++)
                {
                    if (i != ChannelNumber)
                    {
                        SoloMuteButton(i);
                    }
                }

                soloChannelValue = ChannelNumber;
            }
        }

        public int SoloChannel(int value)
        {
            return soloChannelValue = value;
        }

        public void SoloMuteButton(int ChannelNumber)
        {
            fader[ChannelNumber].isMute = true;
            masterMixer.SetFloat(channelOnMixer[ChannelNumber], -80);
        }

        public void SoloUnmuteButton(int ChannelNumber)
        {
            fader[ChannelNumber].isMute = false;
            masterMixer.SetFloat(channelOnMixer[ChannelNumber], ValueConverter.Remap(sliderPercentage[ChannelNumber].lastSliderPercentage, 17, 133, (-80 + 30), (0 + 30)));
        }
        #endregion

        //Mute functionality, still testing
        public void MuteButton(int ChannelNumber)
        {
            if (fader[ChannelNumber].isMute == false)
            {
                fader[ChannelNumber].isMute = true;
                masterMixer.SetFloat(channelOnMixer[ChannelNumber], -80);
            }

            else if (fader[ChannelNumber].isMute == true && isSoloActive != true)
            {
                fader[ChannelNumber].isMute = false;
                masterMixer.SetFloat(channelOnMixer[ChannelNumber], ValueConverter.Remap(sliderPercentage[ChannelNumber].lastSliderPercentage, 17, 133, (-80 + 30), (0 + 30)));
            }

            else if (fader[ChannelNumber].isMute == true && isSoloActive == true)
            {

            }
        }

        public IEnumerator DoCheck()
        {
            yield return new WaitForSeconds(5f);
            for (int i = 0; i < channelSignals.Length; i++)
            {
                channelSignals[i].Play();
            }
        }
    }
}
