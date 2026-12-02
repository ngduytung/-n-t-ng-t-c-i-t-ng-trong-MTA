using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject levelSelectPanel;
    public GameObject introPanel;
    public Text introText;

    private string selectedLevel = "";

    void Start()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
        if (introPanel != null) introPanel.SetActive(false);
    }

    public void SelectLevel1()
    {
        selectedLevel = "Level1";
        ShowIntro();
    }

    public void SelectLevel2()
    {
        selectedLevel = "Level2";
        ShowIntro();
    }

    void ShowIntro()
    {
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
        if (introPanel != null) introPanel.SetActive(true);
        if (introText != null) introText.text = "Vào lúc nửa đêm có nhiều việc đã xảy ra...";
    }

    public void EnterSelectedLevel()
    {
        if (!string.IsNullOrEmpty(selectedLevel))
        {
            SceneManager.LoadScene(selectedLevel);
        }
    }
}