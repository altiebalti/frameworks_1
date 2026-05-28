using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject aboutPanel;

    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void ShowAbout()
    {
        if (aboutPanel != null)
            aboutPanel.SetActive(true);
    }

    public void HideAbout()
    {
        if (aboutPanel != null)
            aboutPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}