using Assets.Scripts.Audio;
using Audio.Enums;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioDB", menuName = "Scriptable Objects/Audio Scriptable Object/AudioDB")]
public class AudioDB : ScriptableObject
{
    [SerializeField] private Dictionary<SFXID, AudioClip> sfxList;
    [SerializeField] private Dictionary<MusicID, AudioClip> musicList;
    [SerializeField] private Dictionary<AudioEventsID, AudioEvent> eventList;
    [Header("For now you will have to select the enum options by int")]
    [Header("Remember to start by 0")]
    [SerializeField] private Dictionary<AudioBankID, Dictionary<int, List<AudioClip>>> audioBanks;

    public Dictionary<AudioBankID, AudioBank> BankList = new();

    public void Initialize()
    {
        foreach (var (key, value) in audioBanks)
        {
            BankList.Add(key, new AudioBank(value));
        }
    }

    public Dictionary<SFXID, AudioClip> SfxList
    {
        get
        {
            return sfxList;
        }
    }

    public Dictionary<MusicID, AudioClip> MusicList
    {
        get
        {
            return musicList;
        }
    }

    

    public Dictionary<AudioEventsID, AudioEvent> EventList
    {
        get
        {
            return eventList;
        }
    }
}