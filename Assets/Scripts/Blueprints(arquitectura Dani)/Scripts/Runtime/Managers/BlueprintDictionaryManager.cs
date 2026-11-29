using System;
using System.Collections.Generic;
using System.Linq;
using Blueprints_arquitectura_Dani_.EventRelay;
using UnityEngine;
using UnityEngine.Serialization;

namespace Blueprints_arquitectura_Dani_.Runtime.Managers
{
    public class BlueprintDictionaryManager : MonoBehaviour
    {
        
        public static BlueprintDictionaryManager Instance { get; private set; }
        //Listas
        [SerializeField] private List<GameObject> triggerObjects = new();      
        [SerializeField] private List<GameObject> interactObjects = new();
        [SerializeField] private List<GameObject> referenceObjects = new();
        [SerializeField] private List<GameObject> referenceInteractable = new();
        [SerializeField] private List<GameObject> referenceNpc = new();
        [SerializeField] private List<GameObject> referenceTrigger = new();
        [SerializeField] private List<GameObject> npcObjects = new();
        
        private void OnEnable() => RebuildDictionary();
        //[SerializeField] private DictionarySO dictionarySo; 
        public Dictionary<NodeTypes, (List<GameObject>list, Type eventRelayType)> nodeDictionary = new();
        
        //Diccionarios
        public Dictionary <string, List<RuntimeNodeGroup>> triggerDictionary = new ();
        public Dictionary <string, List<RuntimeNodeGroup>> interactDictionary = new ();
        public Dictionary <string,List<RuntimeNodeGroup>> npcDictionary = new ();
        public List<RuntimeNodeGroup> itemCollectedGroups = new();
        public  List<RuntimeNodeGroup> dialogueEndList = new ();
        public  List<RuntimeNodeGroup> dialogueEventTrigger = new ();
        void RebuildDictionary()
        {
            nodeDictionary[NodeTypes.Trigger] = (triggerObjects, typeof(TriggerEnterRelay));
            nodeDictionary[NodeTypes.Interactable] = (interactObjects, null);
            nodeDictionary[NodeTypes.ReferenceGo] = (referenceObjects, null);
            nodeDictionary[NodeTypes.InteractableNpc]= (npcObjects, null);
            nodeDictionary[NodeTypes.ReferenceInteractable]= (referenceInteractable, null);
            nodeDictionary[NodeTypes.ReferenceNpc]= (referenceNpc, null);
            nodeDictionary[NodeTypes.ReferenceTrigger]= (referenceTrigger, null);
        }
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        
#if UNITY_EDITOR
        public static event System.Action NodesChanged;
#endif
        public void AddToList(GameObject go,NodeTypes type)
        {
            RebuildDictionary();
            if (!nodeDictionary.TryGetValue(type, out var entry))
            {
                Debug.LogWarning($"[Manager] Tipo {type} no registrado");
                return;
            }

            if (nodeDictionary[type].eventRelayType != null)
            {
                var col = go.GetComponentInChildren<Collider2D>();
                if (col == null)
                {
                    Debug.LogWarning($"[Manager] '{go.name}' no tiene Collider2D", go);
                }
                else if (!col.TryGetComponent(entry.eventRelayType, out _))
                {
                    col.gameObject.AddComponent(entry.eventRelayType);
                }
            }

            CleanNullsFromList(entry.list);
            if (!entry.list.Contains(go))
                entry.list.Add(go);
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            NodesChanged?.Invoke();
#endif

// #if UNITY_EDITOR
//             UnityEditor.EditorUtility.SetDirty(this);
//             dictionarySo?.AddName(trigger.name);
// #endif
        }

        public void AddToDictionary(NodeTypes type, string name, RuntimeNodeGroup group)
        {
            switch (type)
            {
                case NodeTypes.Trigger:
                    AddToGroupList(triggerDictionary, name, group);
                    break;
                case NodeTypes.Interactable:
                    AddToGroupList(interactDictionary, name, group);
                    break;
                case NodeTypes.InteractableNpc:
                    AddToGroupList(npcDictionary, name, group);
                    break;
                case NodeTypes.OnItemColleted:
                    itemCollectedGroups.Add(group);
                    break;
                case NodeTypes.OnDialogueEnd:
                    dialogueEndList.Add(group);
                    break;
                case NodeTypes.OnDialogueEventTrigger:
                    dialogueEventTrigger.Add(group);
                    break;
            }
        }

        private static void AddToGroupList(Dictionary<string, List<RuntimeNodeGroup>> dict, string name, RuntimeNodeGroup group)
        {
            if (!dict.TryGetValue(name, out var list))
            {
                list = new List<RuntimeNodeGroup>();
                dict[name] = list;
            }

            list.Add(group);
        }

        public void CleanNullsFromList(List<GameObject> list)
        { 
            list.RemoveAll(g => g == null);
        }
        
            

        public bool HasTrigger(string key)
        {
            if (!nodeDictionary.TryGetValue(NodeTypes.Trigger, out var entry)) return false;
            foreach (var g in entry.list)
                if (g != null && g.name == key) return true;
            return false;
        }
        
        public List<GameObject> GetObjects(NodeTypes type)
        {
            RebuildDictionary();
            return nodeDictionary.TryGetValue(type, out var entry)
                ? entry.list
                : new List<GameObject>();
        }
        
        public GameObject Resolve(NodeTypes type, string key)
        {
            if (!nodeDictionary.TryGetValue(type, out var entry)) return null;

            foreach (var go in entry.list)
                if (go != null && go.name == key)
                    return go;

            return null;
        }
        public GameObject ResolveReference(string key)
        {
            foreach (var type in new[] { NodeTypes.ReferenceGo, NodeTypes.ReferenceInteractable, NodeTypes.ReferenceNpc,NodeTypes.ReferenceTrigger })
            {
                var go = Resolve(type, key);
                if (go != null) return go;
            }
            return null;
        }
           
    }
}