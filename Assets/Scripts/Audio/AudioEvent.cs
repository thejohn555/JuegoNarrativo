using Assets.Scripts.EventBuses;
using Audio.Enums;
using EventBuses;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioEvent", menuName = "Scriptable Objects/Audio Scriptable Object/AudioEvent")]
public class AudioEvent : ScriptableObject
{
    private static WaitForSeconds _waitForSeconds0_2 = new WaitForSeconds(0.2f);
    [SerializeField] private EventBusSO eventBus;
    [SerializeField] private List<AudioClip> sfx;
    [SerializeField] private SoundOptions soundOptions;
    [SerializeField] private VarOptions varOptions;
    
    [SerializeField] private bool usingAudioBank;
    [SerializeField] private AudioBankID bankType;
    [SerializeField] public bool loop;

    private int varValue = 0;
    private Dictionary<int, List<AudioClip>> bankValue = new Dictionary<int, List<AudioClip>>();

    public void Initialize()
    {
       //eventBus.Subscribe<OnAudioVarChange<AudioEnums>>();
    }

    public void Play(AudioSource audioSource, Func<IEnumerator, Coroutine> coroutineMethod)
    {
            switch (usingAudioBank)
            {
                case true:
                    switch (soundOptions)
                    {

                        case SoundOptions.Sequentially:

                            coroutineMethod.Invoke(SequentialAudio(audioSource));
                            break;

                        case SoundOptions.Random:

                            int index = UnityEngine.Random.Range(0, bankValue[varValue].Count);
                            eventBus.Publish<OnSFXPlay>(new OnSFXPlay(bankValue[varValue][index], audioSource));

                            break;

                        case SoundOptions.Single:
                            eventBus.Publish<OnSFXPlay>(new OnSFXPlay(bankValue[varValue][0], audioSource));
                            break;
                    }

                    break;

                case false:
                    switch (soundOptions)
                    { 
                        case SoundOptions.Sequentially:

                            coroutineMethod.Invoke(SequentialAudio(audioSource));
                            break;

                        case SoundOptions.Random:

                            int index = UnityEngine.Random.Range(0, sfx.Count);

                            eventBus.Publish<OnSFXPlay>(new OnSFXPlay(sfx[index], audioSource));
                            

                            break;

                        case SoundOptions.Single:
                             eventBus.Publish<OnSFXPlay>(new OnSFXPlay(sfx[0], audioSource));
                        break;
                    }
                    break;
            }

    }

    private IEnumerator SequentialAudio( AudioSource audioSource)
    {
        if(usingAudioBank == false)
        {
            for (int i = 0; i < sfx.Count; i++)
            {
                eventBus.Publish<OnSFXPlay>(new OnSFXPlay(sfx[i], audioSource));
                yield return new WaitForSeconds(sfx[i].length);
            }
        }
        else
        {
            for (int i = 0; i < bankValue[varValue].Count; i++)
            {
                eventBus.Publish<OnSFXPlay>(new OnSFXPlay(bankValue[varValue][i], audioSource));
                yield return new WaitForSeconds(sfx[i].length);
            }
        }
        
    }

}
