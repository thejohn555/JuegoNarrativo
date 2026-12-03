using System;
using Assets.Scripts.Camera;
using UnityEngine;

namespace Blueprints_arquitectura_Dani_.Runtime
{
    public class BlueprintsEventManager :  MonoBehaviour
    {
        public static BlueprintsEventManager Instance { get; private set; }
        
        public event Action<NodeTypes, GameObject> OnEvent;
        public event Action<string> OnGetLastGuid;
        public event Action<GameObject> OnStartBark;
        public event Action<string> OnDialogueEventTrigger;
        
        
        public Func<string, bool> IsHoldingItem;
        public Func<bool> ConsumeItem;
        public Func<GameObject, string, bool> AddItemToInventory; //Actualizado
        public Action<GameObject> StartNpcDialogue;
        public Action<string, string> ChangeNpcState;
        public Action<GameObject, bool> SetInteractable;
        public Action<bool> SetMovement;
       
        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void Raise(NodeTypes type, GameObject source)
        {
            Debug.Log("Raise");
            OnEvent?.Invoke(type, source);
        }

        public void GetLastGuid(string guid)
        {
            //Debug.Log($"Lanzado Get LastGuid: {guid}");
            OnGetLastGuid?.Invoke(guid);
        }

        public void StartBark(GameObject source)
        {
            OnStartBark?.Invoke(source);
        }
        public void DialogueEventTrigger(string id)
        {
            OnDialogueEventTrigger?.Invoke(id);
        }
    }
}