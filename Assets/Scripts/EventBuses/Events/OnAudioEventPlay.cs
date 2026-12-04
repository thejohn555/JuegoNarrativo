using Audio.Enums;
using EventBuses;
using System;
using System.Collections.Generic;
using System.Text;
using Unity.Burst.CompilerServices;
using UnityEngine;


public struct OnAudioEventPlay : IEvent
{
    public AudioEventsID eventID;
    public AudioSource audioSource;

    public bool loop;


    public OnAudioEventPlay(AudioEventsID eventID, AudioSource audioSource, bool loop = false)
    {
        this.eventID = eventID;
        this.audioSource = audioSource;
        this.loop = loop;
    }
}

