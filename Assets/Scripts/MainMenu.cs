using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] GameObject mainPanel;
    [SerializeField] GameObject levelsPanel;

    [Header("Main buttons")]
    [SerializeField] Button startButton;
    [SerializeField] Button exitButton;

    [Header("Level buttons")]
    [SerializeField] Button[] levelButtons;
    [SerializeField] string[] levelSceneNames;
    void Awake()
    {
        if (startButton != null) startButton.onClick.AddListener(() => ShowPanel(levelsPanel));
        if (exitButton != null) exitButton.onClick.AddListener(Exit);

        if (levelButtons != null)
        {
            for (int i = 0; i < levelButtons.Length; i++)
            {
                int idx = i;
                if (levelButtons[idx] != null)
                    levelButtons[idx].onClick.AddListener(() => OnLevelClicked(idx));
            }
        }

        ShowPanel(mainPanel);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ShowPanel(mainPanel);
        }
    }

    void ShowPanel(GameObject panel)
    {
        if (mainPanel != null) mainPanel.SetActive(panel == mainPanel);
        if (levelsPanel != null) levelsPanel.SetActive(panel == levelsPanel);
    }

    void OnLevelClicked(int index)
    {
        if (index < 0) return;

        if (levelSceneNames != null && index < levelSceneNames.Length && !string.IsNullOrEmpty(levelSceneNames[index]))
        {
            SceneManager.LoadScene(levelSceneNames[index]);
        }
        else
        {
            Debug.LogWarning($"MainMenu: сцена для уровня {index} не задана.");
        }
    }

    public void Exit()
    {
        Debug.Log("Выход из игры");
    }

    public void BackToMain()
    {
        ShowPanel(mainPanel);
    }
}
