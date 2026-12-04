using Assets.Scripts.EventBuses;
using Audio.Enums;
using Player;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Player
{
    public class PlayerAudioSystem : PlayerSystem
    {
        public void WalkingSounds()
        {
            main.EventBus.Publish<OnAudioEventPlay>(new OnAudioEventPlay(AudioEventsID.Footsteps, main.audioSource));
        }
        
    }
}