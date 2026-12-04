using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.EventBuses;
using EventBuses;
using Interactives;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Managers
{
    public class SceneGameManager:Singleton<SceneGameManager>
    {
        public Vector3 SavedPosition{get; private set;} = new Vector3(-13.13f,-3.11f,0f);
        public int SavedOrientation{get; private set;}
        [SerializeField] EventBusSO eventBus;
        [SerializeField] NPC Kidnapper;
        [SerializeField] private string sceneToLoadName;
        public void SwapScene(Door door)
        {
            if (door == null)
            {
                Debug.LogError("No se puede cambiar de escena: la puerta de destino es nula.", this);
                return;
            }

            SavedPosition = door.transform.position;
            SavedOrientation = door.Orientation;

            string destinationSceneName = door.gameObject.scene.name;
            if (destinationSceneName != SceneManager.GetActiveScene().name)
            {
                //SceneManager.LoadScene(destinationSceneName);
                UIManager.Instance.LoadScene(destinationSceneName);
                return;
            }

            Player.PlayerMain player = FindFirstObjectByType<Player.PlayerMain>();
            if (player == null)
            {
                Debug.LogError("No se encontró PlayerMain para actualizar su posición.", this);
                return;
            }

            player.transform.position = SavedPosition;
            if (SavedOrientation == -1)
                player.transform.eulerAngles += new Vector3(0f, 0f, 180f);
        }

        public void SwapScene()
        {
            //SceneManager.LoadScene(Index);
            UIManager.Instance.LoadScene(sceneToLoadName);
        }

        private void OnEnable()
        {
            Debug.Log("Suscrito al acabar dialogo");
            eventBus.Subscribe<OnDialogueEndedEvent>(OnDialogueEnded);
        }

        private void OnDialogueEnded(OnDialogueEndedEvent obj)
        {
            Debug.Log("OnDialgue end");
            Debug.Log($"evento id: {obj.NpcID }, Kinapper NPC: {Kidnapper.npcID}");
            if ( obj.NpcID != Kidnapper.npcID) return;
            Debug.Log("Lanzamos corrutinas");
            StartCoroutine(CheckStateNextFrame());
        }

        private IEnumerator CheckStateNextFrame()
        {
            Debug.Log("Corrutina");
            yield return null;

            if (Kidnapper != null && Kidnapper.currentStateId == "KidnapperGiveAle")
            {
                Debug.Log("Cambio de escena");
                SwapScene();
            }
                
        }
    }
}
