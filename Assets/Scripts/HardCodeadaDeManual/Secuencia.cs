using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HardCodeadaDeManual
{
    public class Secuencia:MonoBehaviour
    {
        [SerializeField] private Image[] pages;
        [SerializeField] private string nextLevel;

        private Image currentPage;
        private int currentPageIdx;

        private void Start()
        {
            foreach (Image page in pages)
            {
                page.enabled = false;
            }

            currentPageIdx = 0;
            currentPage = pages[currentPageIdx];
            currentPage.enabled = true;
        }

        public void NextPage()
        {
            if (currentPage == pages[pages.Length - 1])
            {
                UIManager.Instance.LoadScene(nextLevel);
            }
            else
            {
                StartCoroutine(TransitionToNextPage());
            }
        }

        private IEnumerator TransitionToNextPage()
        {
            yield return UIManager.Instance.Fade(1f);
            currentPageIdx++;
            currentPage.enabled = false;
            currentPage = pages[currentPageIdx];
            currentPage.enabled = true;
            yield return UIManager.Instance.Fade(0f);
        }
    }
}