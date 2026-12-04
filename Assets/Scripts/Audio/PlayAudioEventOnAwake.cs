using Assets.Scripts.EventBuses;
using Audio.Enums;
using EventBuses;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Audio
{
    [RequireComponent(typeof(AudioSource))]
    internal class PlayAudioEventOnAwake : MonoBehaviour
    {
        [SerializeField] private EventBusSO eventBus;
        [SerializeField] private AudioEventsID id;
        [SerializeField] private float delay;
        


        public void Start()
        {
            StartCoroutine(PlayEvent());
        }

        private IEnumerator PlayEvent()
        {
            yield return new WaitForSeconds(delay);
            eventBus.Publish<OnAudioEventPlay>(new OnAudioEventPlay(id, GetComponent<AudioSource>()));
        }
    }
}
