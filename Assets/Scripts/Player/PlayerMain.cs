using System;
using EventBuses;
using Managers;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(PlayerMovementSystem))]
    public class PlayerMain : MonoBehaviour
    {
        [HideInInspector] public EventBusSO  EventBus;
        [SerializeField] private InputActionsSO inputReader;
        [SerializeField] public LayerMask whatIsClickable;
        [HideInInspector] public Animator animator;
        [HideInInspector] public AudioSource audioSource;

        public PlayerMovementSystem MovementSystem { get; private set; }

        public Camera Cam { get; private set; }


        private void Awake()
        {
            inputReader.Inicialize();
            EventBus=inputReader.EventBus;
            Cam = Camera.main;
            MovementSystem = GetComponent<PlayerMovementSystem>();
            animator = GetComponentInChildren<Animator>();
            audioSource = GetComponent<AudioSource>();
        }

        private void Start()
        {
            transform.position = SceneGameManager.Instance.SavedPosition;
            if (SceneGameManager.Instance.SavedOrientation == -1)
            {
                transform.eulerAngles += new Vector3(0f, 0f, 180f);
            }
        }
    }
}
