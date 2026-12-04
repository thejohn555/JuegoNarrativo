using Audio.Enums;
using EventBuses;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.EventBuses.Events
{
    public struct OnMusicPlay : IEvent
    {
        public MusicID musicClip;

        public OnMusicPlay(MusicID audioClip)
        {
            this.musicClip = audioClip;
        }
    }
}