using MoonlightTools.AudioSystem;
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

    private void Start()
    {
        AudioManager.Instance.PlayMusicCrossFade($"music_title");
    }

    // ======== Functionalities ========

    private void StartGame()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        SceneLoadingManager.Instance.GotoGame();
    }

    private void QuitGame()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        Application.Quit();
    }
}
