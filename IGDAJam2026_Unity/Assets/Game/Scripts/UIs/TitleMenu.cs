using UnityEngine;
using UnityEngine.UI;

public class TitleMenu : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    
    // ======== Unity Message ========

    private void Awake()
    {
        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    // ======== Functionalities ========

    private void StartGame()
    {
        SceneLoadingManager.Instance.GotoGame();
    }

    private void QuitGame()
    {
        Application.Quit();
    }
}
