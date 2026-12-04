using Audio.Enums;
using EventBuses;
using System;
using System.Collections.Generic;
using System.Text;


public struct OnAudioVarChange  :   IEvent
{
    public AudioBankID id;
    public int value;

    public OnAudioVarChange(AudioBankID id,int value)
    {
        this.value = value;
        this.id = id;
    }
}