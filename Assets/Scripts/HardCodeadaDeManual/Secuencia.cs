using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HardCodeadaDeManual
{
    public class Secuencia:MonoBehaviour
    {
        [SerializeField] private GameObject firstCanvas;
        [SerializeField] private GameObject secondCanvas;

        [SerializeField] private float firstWaitTime = 3f;
        [SerializeField] private float secondWaitTime = 3f;

        [SerializeField] private string nextLevel;

        private void Start()
        {
            firstCanvas.SetActive(false);
            secondCanvas.SetActive(false);

            StartCoroutine(PlaySequence());
        }

        private IEnumerator PlaySequence()
        {
            firstCanvas.SetActive(true);
            yield return new WaitForSeconds(firstWaitTime);

            firstCanvas.SetActive(false);
            secondCanvas.SetActive(true);
            yield return new WaitForSeconds(secondWaitTime);

            SceneManager.LoadScene(nextLevel);
        }
    }
}