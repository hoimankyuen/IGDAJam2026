using DG.Tweening;
using MoonlightTools.AudioSystem;
using MoonlightTools.SaveDataSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TitleMenu : MonoBehaviour
{
    [Header("Components (Core)")]
    [SerializeField] private CanvasGroup canvasGroup;
    
    [Header("Components (Main Page)")] 
    [SerializeField] private GameObject mainPage;
    [SerializeField] private Button startButton;
    [SerializeField] private Button skipTutorialButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button creditButton;
    [SerializeField] private Button quitButton;
    
    [Space]
    [SerializeField] private TMP_Text skipTutorialText;
    [SerializeField] private TMP_Text continueText;
    
    [Header("Components (Credit Page)")]
    [SerializeField] private GameObject creditPage;
    [SerializeField] private Button backButton;

    [Header("Settings")] 
    [SerializeField] private Color defaultTextColour;
    [SerializeField] private Color disabledTextColour;
    
    // ======== Unity Message ========

    private void Awake()
    {
        startButton.onClick.AddListener(StartGame);
        skipTutorialButton.onClick.AddListener(SkipTutorial);
        continueButton.onClick.AddListener(Continue);
        creditButton.onClick.AddListener(Credit);
        quitButton.onClick.AddListener(QuitGame);
        backButton.onClick.AddListener(Back);
    }

    private void Start()
    {
        AudioManager.Instance.PlayMusicCrossFade($"music_title");
        
        canvasGroup.DOFade(1f, 0.5f);
        mainPage.SetActive(true);
        creditPage.SetActive(false);

        bool tutorialWatched = SaveDataManager.Instance.GetInt(SaveDataCategory.Shared, "TutorialWatched") > 0;
        skipTutorialText.color = tutorialWatched ? defaultTextColour : disabledTextColour;
        skipTutorialButton.interactable = tutorialWatched;
        
        bool canContinue = SaveDataManager.Instance.GetInt(SaveDataCategory.Shared, "CanContinue") > 0;
        continueText.color = canContinue ? defaultTextColour : disabledTextColour;
        continueButton.interactable = canContinue;
    }

    // ======== Functionalities ========

    private void StartGame()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        CrossSceneData.Instance.ShowTutorial = true;
        CrossSceneData.Instance.FromContinue = false;
        SceneLoadingManager.Instance.GotoGame();
    }
    
    private void SkipTutorial()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        CrossSceneData.Instance.ShowTutorial = false;
        CrossSceneData.Instance.FromContinue = false;
        SceneLoadingManager.Instance.GotoGame();
    }

    private void Continue()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        CrossSceneData.Instance.ShowTutorial = false;
        CrossSceneData.Instance.FromContinue = true;
        SceneLoadingManager.Instance.GotoGame();
    }

    private void Credit()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        mainPage.SetActive(false);
        creditPage.SetActive(true);
    }
    
    private void QuitGame()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        Application.Quit();
    }
    
    private void Back()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        mainPage.SetActive(true);
        creditPage.SetActive(false);
    }
}
