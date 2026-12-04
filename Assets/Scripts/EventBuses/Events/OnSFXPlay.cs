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


        public OnSFXPlay(SFXID audio, AudioSource audioSource)
        {
            this.sfxClip = audio;
            audioBank = AudioBankID.NULL;
            this.audioSource = audioSource;
            audioClip = null; 
        }

        public OnSFXPlay(AudioBankID audioEvent, AudioSource audioSource)
        {
            this.audioBank = audioEvent;
            sfxClip = SFXID.NULL;
            this.audioSource = audioSource;
            audioClip = null;
        }
        public OnSFXPlay(AudioClip audioClip, AudioSource audioSource)
        {
            this.audioClip = audioClip;
            this.audioSource = audioSource;
            sfxClip = SFXID.NULL;
            audioBank = AudioBankID.NULL;
        }
    }
}