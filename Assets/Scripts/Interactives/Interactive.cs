using Assets.Scripts.Camera;
using System;
using System.Collections.Generic;
using Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Serialization;
using Player;
using Assets.Scripts.EventBuses;

namespace Interactives
{
    [RequireComponent(typeof(Outliner))]
    public abstract class Interactive:MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    { 
        [field: SerializeField] public float InteractionDistance { get; private set; } = 1.5f;
        [field: SerializeField, FormerlySerializedAs("<VisualOffset>k__BackingField")]
        public Vector2 InteractionOffset { get; private set; } = Vector2.zero;
        [SerializeField] private bool showInteractionGizmo = true;
        public RuntimeDialogueGraph description;
        [SerializeField] protected Texture2D interactionCursor;
        [SerializeField] private Vector2 cursorHotspot = Vector2.zero;
        protected Outliner outline;
        public bool IsInteractable { get; private set; } = true;
        public int soundType = -1;

        protected virtual void OnEnable()
        {
            ItemInteractManager.Instance.PublishItem(this);
        }

        protected virtual void Start()
        {
            outline = GetComponent<Outliner>();
            outline.SwapOutline();
        }

        protected virtual void OnDisable()
        {
            if (ItemInteractManager.TryGetInstance(out var manager))
                manager.UnPublishItem(this);
        }

        protected virtual void OnDrawGizmosSelected()
        {
            if (!showInteractionGizmo) return;

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position + (Vector3)InteractionOffset, InteractionDistance);
        }

        public abstract void Interact(GameObject interactor);
        public void TryInteract(GameObject interactor)//Nuevo
        {
            if (!IsInteractable) return;
            Interact(interactor);
            if (interactor.gameObject.TryGetComponent<PlayerMain>(out PlayerMain main))
            {
                if(soundType >= 0)
                {
                    main.EventBus.Publish<OnAudioVarChange>(new OnAudioVarChange(Audio.Enums.AudioBankID.ItemBank, soundType));
                    main.EventBus.Publish<OnSFXPlay>(new OnSFXPlay(Audio.Enums.AudioBankID.ItemBank,main.audioSource,0));
                }
                
            }
        }

        public void ShowDescription(GameObject interactor)
        {
            if (description == null || interactor == null) return;

            DialogueData monologueCameraData = new DialogueData
            {
                targetPosition = interactor.transform,
                cameraOffset = Vector3.zero,
                zoom = Camera.main.orthographicSize,
                smoothTime = 0.2f,
                moveCamera = false,
                zoomCamera = false,
                isDialogue = false,
                speakers = new Dictionary<string, SpeakerData>
                {
                    { "Conan", new SpeakerData { transform = interactor.transform, textColor = Color.white } }
                }
            };

            DialogueManager.Instance.StartDialogue(description, monologueCameraData);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            //Cambio del cursor
            if (!IsInteractable) return;
            if (interactionCursor != null)
                Cursor.SetCursor(interactionCursor, new Vector2(58f,12f), CursorMode.Auto);
            UseOutliner(false);
        }

        public void UseOutliner(bool active)
        {
            outline.SetInteractionHighlight(active);
            outline.SwapOutline();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            //Cambio del cursor
            if (!IsInteractable) return;
            Cursor.SetCursor(null, new Vector2(58f,12f), CursorMode.Auto);
            UseOutliner(false);
        }
        public void SetInteractable(bool value)//Nuevo hecho por Nacho
        {
            Debug.Log($"[Interactive] {name} enabled = {value}");
            IsInteractable = value;
            if (!value)
                Cursor.SetCursor(null, new Vector2(58f,12f), CursorMode.Auto);
        }
        
    }
}
