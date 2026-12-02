using EventBuses;
using System.Collections;
using UnityEngine;
using Audio.Enums;

namespace Assets.Scripts.EventBuses
{
    public struct OnSFXPlay : IEvent
    {
        public AudioEventsID audioEvent;
        public SFXID sfxClip;
        public AudioSource audioSource;
        public AudioClip audioClip;


        public OnSFXPlay(SFXID audio, AudioSource audioSource)
        {
            this.sfxClip = audio;
            audioEvent = AudioEventsID.NULL;
            this.audioSource = audioSource;
            audioClip = null;
        }

        public OnSFXPlay(AudioEventsID audioEvent, AudioSource audioSource)
        {
            this.audioEvent = audioEvent;
            sfxClip = SFXID.NULL;
            this.audioSource = audioSource;
            audioClip = null;
        }
        public OnSFXPlay(AudioClip audioClip, AudioSource audioSource)
        {
            this.audioClip = audioClip;
            this.audioSource = audioSource;
            sfxClip = SFXID.NULL;
            audioEvent = AudioEventsID.NULL;
        }
    }
}