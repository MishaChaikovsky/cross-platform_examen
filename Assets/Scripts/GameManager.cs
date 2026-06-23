using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Economy")]
    public int gold = 0;
    private int enemiesKilled = 0;
    private int totalCoinsDropped = 0;
    private int maxCoins = 200;

    [Header("Upgrade Levels")]
    private int castleUpgradeLevel = 1;
    private int archerUpgradeLevel = 1;

    [Header("UI References")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI notificationText;
    public Image healthBarFill;
    public GameObject gameOverPanel;

    [Header("Victory Panels")]
    public GameObject victoryPanel;
    public GameObject finalVictoryPanel;

    [Header("Pause Menu")]
    public GameObject pausePanel; 
    private bool isPaused = false; 

    [Header("Castle Reference")]
    private BaseHealth castleHealth;

    private Coroutine notificationCoroutine;

    private void Awake()
    {
        Time.timeScale = 1f;
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        GameObject castle = GameObject.Find("MainCastle");
        if (castle != null)
        {
            castleHealth = castle.GetComponent<BaseHealth>();
            if (castleHealth != null)
            {
                castleHealth.OnDeath.AddListener(GameOver);
                castleHealth.OnHealthChanged.AddListener((curr, max) => UpdateUI());
            }
        }

        if (notificationText != null) notificationText.gameObject.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (finalVictoryPanel != null) finalVictoryPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false); 

        UpdateUI();
    }

    
    private void Update()
    {
        
        if ((victoryPanel != null && victoryPanel.activeSelf) ||
            (finalVictoryPanel != null && finalVictoryPanel.activeSelf) ||
            (gameOverPanel != null && gameOverPanel.activeSelf))
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f; 
    }
    // -------------------------

    public void UpdateUI()
    {
        if (goldText != null) goldText.text = gold.ToString();
        if (castleHealth != null && healthBarFill != null)
        {
            healthBarFill.fillAmount = castleHealth.currentHealth / castleHealth.maxHealth;
        }
    }

    public bool CanDropCoin()
    {
        enemiesKilled++;
        if (enemiesKilled <= 4) return false;
        if (totalCoinsDropped >= maxCoins) return false;
        totalCoinsDropped++;
        return true;
    }

    public void AddGold(int amount)
    {
        gold += amount;
        UpdateUI();
    }

    public void RewardGoldDelayed(float delay)
    {
        StartCoroutine(DelayedGoldRoutine(delay));
    }

    private IEnumerator DelayedGoldRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        AddGold(10);
    }

    public bool SpendGold(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            UpdateUI();
            return true;
        }
        return false;
    }

    public void TakeDamage(int amount)
    {
        if (castleHealth != null) castleHealth.TakeDamage(amount);
    }

    private void GameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void UpgradeCastleLevel2()
    {
        if (castleUpgradeLevel == 1 && SpendGold(100) && castleHealth != null)
        {
            castleHealth.maxHealth = 110;
            castleHealth.Heal(110);
            castleUpgradeLevel = 2;
            TriggerNotification("Upgraded to Level 2!\nCastle Health: 110");
            PlayerPrefs.SetInt("CastleUpgradeLevel", 2);  
            PlayerPrefs.Save();
            var selected = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            if (selected != null)
                selected.GetComponent<Button>().interactable = false;
        }
    }

    public void UpgradeCastleLevel3()
    {
        if (castleUpgradeLevel == 2 && SpendGold(120) && castleHealth != null)
        {
            castleHealth.maxHealth = 120;
            castleHealth.Heal(120);
            castleUpgradeLevel = 3;
            TriggerNotification("Upgraded to Level 3!\nCastle Health: 120");
            PlayerPrefs.SetInt("CastleUpgradeLevel", 3);  
            PlayerPrefs.Save();
            var selected = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            if (selected != null)
                selected.GetComponent<Button>().interactable = false;
        }
    }

    public void UpgradeTowerLevel2()
    {
        if (archerUpgradeLevel == 1 && SpendGold(100))
        {
            TowerAI[] towers = Object.FindObjectsByType<TowerAI>(FindObjectsSortMode.None);
            foreach (TowerAI tower in towers) tower.fireRate *= 1.5f;
            archerUpgradeLevel = 2;
            TriggerNotification("Upgraded to Level 2!\n1.5x Speed");
            PlayerPrefs.SetInt("ArcherUpgradeLevel", 2);
            PlayerPrefs.Save();
            var selected = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            if (selected != null)
                selected.GetComponent<Button>().interactable = false;
        }
    }

    public void UpgradeTowerLevel3()
    {
        if (archerUpgradeLevel == 2 && SpendGold(120))
        {
            TowerAI[] towers = Object.FindObjectsByType<TowerAI>(FindObjectsSortMode.None);
            foreach (TowerAI tower in towers) tower.damage += 5;
            archerUpgradeLevel = 3;
            TriggerNotification("Upgraded to Level 3!\nDamage +5");
            PlayerPrefs.SetInt("ArcherUpgradeLevel", 3);
            PlayerPrefs.Save();
            var selected = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            if (selected != null)
                selected.GetComponent<Button>().interactable = false;
        }
    }

    public void TriggerNotification(string message)
    {
        if (notificationCoroutine != null) StopCoroutine(notificationCoroutine);
        notificationCoroutine = StartCoroutine(ShowNotification(message));
    }

    private IEnumerator ShowNotification(string message)
    {
        if (notificationText != null)
        {
            notificationText.text = message;
            notificationText.gameObject.SetActive(true);
            yield return new WaitForSeconds(3f);
            notificationText.gameObject.SetActive(false);
        }
    }

    public void LevelComplete()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Level1_3" || currentScene == "Level2_3" || currentScene == "Level3_3")
        {
            if (finalVictoryPanel != null) finalVictoryPanel.SetActive(true);
        }
        else
        {
            if (victoryPanel != null) victoryPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Level1") { PlayerPrefs.SetInt("ArcherA_Level", 2); SceneManager.LoadScene("Level1_2"); }
        else if (currentScene == "Level1_2") { PlayerPrefs.SetInt("ArcherA_Level", 3); SceneManager.LoadScene("Level1_3"); }
        else if (currentScene == "Level2") { PlayerPrefs.SetInt("ArcherB_Level", 2); SceneManager.LoadScene("Level2_2"); }
        else if (currentScene == "Level2_2") { PlayerPrefs.SetInt("ArcherB_Level", 3); SceneManager.LoadScene("Level2_3"); }
        else if (currentScene == "Level3") { PlayerPrefs.SetInt("ArcherC_Level", 2); SceneManager.LoadScene("Level3_2"); }
        else if (currentScene == "Level3_2") { PlayerPrefs.SetInt("ArcherC_Level", 3); SceneManager.LoadScene("Level3_3"); }

        PlayerPrefs.Save();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        PlayerPrefs.SetInt("ArcherUpgradeLevel", 1);
        PlayerPrefs.SetInt("CastleUpgradeLevel", 1);
        PlayerPrefs.Save();
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGameApp()
    {
        Debug.Log("Exiting the Game...");
        Application.Quit();
    }
}