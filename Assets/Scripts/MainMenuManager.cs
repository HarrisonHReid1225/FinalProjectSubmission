using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainButtonsPanel;
    public GameObject manualPanel;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(true);
        if (manualPanel != null) manualPanel.SetActive(false);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OpenManual()
    {
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(false);
        if (manualPanel != null) manualPanel.SetActive(true);
    }

    public void CloseManual()
    {
        if (manualPanel != null) manualPanel.SetActive(true);
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(true);
        if (manualPanel != null) manualPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Exiting Application...");
        Application.Quit();
    }
}