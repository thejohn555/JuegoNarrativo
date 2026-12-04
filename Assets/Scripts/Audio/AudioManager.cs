using Assets.Scripts.Audio;
using Assets.Scripts.EventBuses;
using Assets.Scripts.EventBuses.Events;
using Audio.Enums;
using EventBuses;
using System.Collections;
using System.ComponentModel.Design;
using UnityEngine;
using UnityEngine.Audio;


public class AudioManager : Singleton<AudioManager>
{
    [SerializeField] private EventBusSO eventBus;
    [SerializeField] private AudioDB audioDB;
    [SerializeField] private AudioMixerSnapshot[] snapshots;
    [SerializeField] private AudioMixer audioMixer;
    //source
    private AudioSource MusicSource;


    public override void Awake()
    {
        base.Awake();

        MusicSource = transform.Find("MusicSource").GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        audioDB.Initialize();
        PlayMusic(new OnMusicPlay(MusicID.MainMenu));
        eventBus.Subscribe<OnMusicPlay>(PlayMusic);
        eventBus.Subscribe<OnSFXPlay>(PlaySFX);
        eventBus.Subscribe<OnAudioEventPlay>(PlayEvent);
        eventBus.Subscribe<OnSnapshotChange>(ChangeSnapshot);
        eventBus.Subscribe<OnAudioVarChange>(ChangeAudioBankValue);
    }

    private void PlayMusic(OnMusicPlay args)
    {
        MusicSource.clip = audioDB.MusicList[args.musicClip];
        MusicSource.Play();
        StartCoroutine(Fader(3,MusicSource));
        MusicSource.loop = true;
    }

    private void PlaySFX(OnSFXPlay args)
    {
        if (args.audioBank == AudioBankID.NULL && args.sfxClip != SFXID.NULL)
        {
            args.audioSource.clip = audioDB.SfxList[args.sfxClip];
            
        }
        else if(args.audioBank == AudioBankID.NULL && args.sfxClip == SFXID.NULL)
        {
            args.audioSource.clip = args.audioClip;
        }
        else
        {
            int value = audioDB.BankList[args.audioBank].Value;
            args.audioSource.clip = audioDB.BankList[args.audioBank].List[value][args.bankIndex]; 
        }
        if(args.playOneShot)
        {
            args.audioSource.PlayOneShot(args.audioSource.clip);
        }
        else
        {
            args.audioSource.Play();
            Debug.Log($"{args.audioSource.clip} played");
        }
        
    }


    private IEnumerator Fader(float time, AudioSource audioSource)
    {
        float clipTime = 0;
        while(clipTime <= audioSource.clip.length)
        {
            clipTime++;
            if(clipTime <= audioSource.clip.length - time)
            {
                audioSource.volume = Mathf.Lerp(0, 1, clipTime / audioSource.clip.length);
            }

            yield return null;
        }
    }
    private void PlayEvent(OnAudioEventPlay args)
    {
        StartCoroutine(Loop(args));
    }

    private IEnumerator Loop(OnAudioEventPlay args)
    {
        do
        {
            int value = 0;
            if (audioDB.EventList[args.eventID].BankType != null&& audioDB.EventList[args.eventID].BankType != AudioBankID.NULL)
            {
               value  = audioDB.BankList[audioDB.EventList[args.eventID].BankType].Value;
                audioDB.EventList[args.eventID].Play(args.audioSource, StartCoroutine, audioDB.BankList[audioDB.EventList[args.eventID].BankType].List[value].Count);
            }
            audioDB.EventList[args.eventID].Play(args.audioSource, StartCoroutine);

            yield return new WaitForSeconds(args.audioSource.clip.length + 3);
        }
        while (audioDB.EventList[args.eventID].loop);
        
    }

    private void ChangeSnapshot(OnSnapshotChange args)
    {
        audioMixer.TransitionToSnapshots(snapshots, args.values, args.time);
    }

    private void ChangeAudioBankValue(OnAudioVarChange args)
    {
        audioDB.BankList[args.id].Value = args.value;
    }

    public AudioDB GetDatabase()
    {
        return audioDB;
    }

    private void OnDisable()
    {
        eventBus.UnSubscribe<OnMusicPlay>(PlayMusic);
        eventBus.UnSubscribe<OnSFXPlay>(PlaySFX);
        eventBus.UnSubscribe<OnAudioEventPlay>(PlayEvent);
        eventBus.UnSubscribe<OnSnapshotChange>(ChangeSnapshot);
        eventBus.UnSubscribe<OnAudioVarChange>(ChangeAudioBankValue);
    }
}