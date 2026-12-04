using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public void Play()
    {
        UIManager.Instance.LoadScene("SecuenceIntroTaberna");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
