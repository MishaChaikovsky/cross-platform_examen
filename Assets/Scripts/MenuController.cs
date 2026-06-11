using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class MenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject panelArcherA;
    public GameObject panelArcherB;
    public GameObject panelArcherC;

    [Header("Error Message UI")]
    public TextMeshProUGUI errorText;

    private void Start()
    {
        CloseAllPanels();
        if (errorText != null) errorText.text = "";
    }

    public void CloseAllPanels()
    {
        if (panelArcherA != null) panelArcherA.SetActive(false);
        if (panelArcherB != null) panelArcherB.SetActive(false);
        if (panelArcherC != null) panelArcherC.SetActive(false);
    }

    public void OpenPanelA() { CloseAllPanels(); panelArcherA.SetActive(true); }
    public void OpenPanelB() { CloseAllPanels(); panelArcherB.SetActive(true); }
    public void OpenPanelC() { CloseAllPanels(); panelArcherC.SetActive(true); }

    public void PlayArcherA_Level1() { SceneManager.LoadScene("Level1"); }
    public void PlayArcherA_Level2()
    {
        if (PlayerPrefs.GetInt("ArcherA_Level", 1) >= 2) SceneManager.LoadScene("Level1_2");
        else StartCoroutine(ShowError("Please complete Level 1 first!"));
    }
    public void PlayArcherA_Level3()
    {
        if (PlayerPrefs.GetInt("ArcherA_Level", 1) >= 3) SceneManager.LoadScene("Level1_3");
        else StartCoroutine(ShowError("Please complete Level 2 first!"));
    }

    public void PlayArcherB_Level1() { SceneManager.LoadScene("Level2"); }
    public void PlayArcherB_Level2()
    {
        if (PlayerPrefs.GetInt("ArcherB_Level", 1) >= 2) SceneManager.LoadScene("Level2_2");
        else StartCoroutine(ShowError("Please complete Level 1 first!"));
    }
    public void PlayArcherB_Level3()
    {
        if (PlayerPrefs.GetInt("ArcherB_Level", 1) >= 3) SceneManager.LoadScene("Level2_3");
        else StartCoroutine(ShowError("Please complete Level 2 first!"));
    }

    public void PlayArcherC_Level1() { SceneManager.LoadScene("Level3"); }
    public void PlayArcherC_Level2()
    {
        if (PlayerPrefs.GetInt("ArcherC_Level", 1) >= 2) SceneManager.LoadScene("Level3_2");
        else StartCoroutine(ShowError("Please complete Level 1 first!"));
    }
    public void PlayArcherC_Level3()
    {
        if (PlayerPrefs.GetInt("ArcherC_Level", 1) >= 3) SceneManager.LoadScene("Level3_3");
        else StartCoroutine(ShowError("Please complete Level 2 first!"));
    }

    private IEnumerator ShowError(string message)
    {
        if (errorText != null)
        {
            errorText.text = message;
            yield return new WaitForSeconds(2f);
            errorText.text = "";
        }
    }
    public void QuitGame()
    {
        Debug.Log("Exiting the Game...");
        Application.Quit();
    }
}