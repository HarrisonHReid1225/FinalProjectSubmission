using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Sanity Settings")]
    public float maxSanity = 100f;
    public float currentSanity;
    public float sanityDepletionRate = 0.166f; // Depletes 100 points over 600 seconds (10 mins)
    public Image sanityBarFill;

    [Header("Win Condition Requirements")]
    public Inventory playerInventory;
    public ItemData oreItem;
    public ItemData woodItem;
    public int requiredOre = 5;
    public int requiredWood = 5;

    [Header("Objective & Build Prompt UI")]
    public TextMeshProUGUI objectiveText;
    public GameObject buildPromptUI;

    [Header("Win / Lose UI Panels")]
    public GameObject winPanel;
    public GameObject losePanel;
    public TextMeshProUGUI loseReasonText;

    private bool gameEnded = false;

    void Start()
    {
        currentSanity = maxSanity;
        UpdateSanityUI();

        if (playerInventory == null)
        {
            playerInventory = GetComponent<Inventory>();
        }
    }

    void Update()
    {
        if (gameEnded) return;

        if (currentSanity > 0)
        {
            currentSanity -= sanityDepletionRate * Time.deltaTime;
            UpdateSanityUI();

            if (currentSanity <= 0)
            {
                currentSanity = 0;
                UpdateSanityUI();
                GameOver("You succumbed to the darkness and lost your sanity!");
                return;
            }
        }

        CheckBuildRequirements();
    }

    void UpdateSanityUI()
    {
        if (sanityBarFill != null)
        {
            sanityBarFill.fillAmount = currentSanity / maxSanity;
        }
    }

    void CheckBuildRequirements()
    {
        if (playerInventory == null) return;

        int currentOre = playerInventory.GetItemCount(oreItem);
        int currentWood = playerInventory.GetItemCount(woodItem);

        bool hasAllMaterials = (currentOre >= requiredOre && currentWood >= requiredWood);

        if (objectiveText != null)
        {
            if (hasAllMaterials)
            {
                objectiveText.text = "Goal: Ready to build shelter!";
            }
            else
            {
                objectiveText.text = $"Goal: Collect Materials\nOre: {currentOre}/{requiredOre}\nWood: {currentWood}/{requiredWood}";
            }
        }

        if (buildPromptUI != null)
        {
            buildPromptUI.SetActive(hasAllMaterials);
        }

        if (hasAllMaterials && Input.GetKeyDown(KeyCode.B))
        {
            BuildHouse();
        }
    }

    void BuildHouse()
    {
        playerInventory.RemoveItem(oreItem, requiredOre);
        playerInventory.RemoveItem(woodItem, requiredWood);
        GameWin();
    }

    public void GameWin()
    {
        gameEnded = true;
        UnlockCursor();
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void GameOver(string reason)
    {
        gameEnded = true;
        UnlockCursor();
        if (loseReasonText != null) loseReasonText.text = reason;
        if (losePanel != null) losePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadTitleScreen()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScene");
    }
}