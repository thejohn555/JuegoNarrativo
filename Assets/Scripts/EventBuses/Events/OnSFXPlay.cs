using EventBuses;
using System.Collections;
using UnityEngine;
using Audio.Enums;

namespace Assets.Scripts.EventBuses
{
    public struct OnSFXPlay : IEvent
    {
        public AudioBankID audioBank;
        public SFXID sfxClip;
        public AudioSource audioSource;
        public AudioClip audioClip;
        public bool playOneShot;
        public int bankIndex; //this is only useful for the audio bank case


        public OnSFXPlay(SFXID audio, AudioSource audioSource,bool playOneShot = false, int bankIndex = 0)
        {
            this.sfxClip = audio;
            audioBank = AudioBankID.NULL;
            this.audioSource = audioSource;
            audioClip = null;
            this.playOneShot = playOneShot;
            this.bankIndex = 0;
        }

        public OnSFXPlay(AudioBankID audioEvent, AudioSource audioSource, int bankIndex, bool playOneShot = false)
        {
            this.audioBank = audioEvent;
            sfxClip = SFXID.NULL;
            this.audioSource = audioSource;
            audioClip = null;
            this.playOneShot = playOneShot;
            this.bankIndex = bankIndex;
        }

        public OnSFXPlay(AudioClip audioClip, AudioSource audioSource, bool playOneShot = false, int bankIndex = 0)
        {
            this.audioClip = audioClip;
            this.audioSource = audioSource;
            sfxClip = SFXID.NULL;
            audioBank = AudioBankID.NULL;
            this.playOneShot = playOneShot;
            this.bankIndex = 0;
        }
    }
}