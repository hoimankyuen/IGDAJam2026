using DG.Tweening;
using MoonlightTools.AudioSystem;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    
    [Header("Normal Group Components")]
    [SerializeField] private CanvasGroup normalGroup;
    [SerializeField] private Button pauseButton;
    
    [Header("Paused Group Components")]
    [SerializeField] private CanvasGroup pausedGroup;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button returnButton;

    [Header("Settings")] 
    [SerializeField] private float showHideDuration;

    private bool _isPauseButtonShowing = true;
    private bool _isPauseMenuShowing = true;
    
    // ======== Unity Message ========

    private void Awake()
    {
        pauseButton.onClick.AddListener(PauseGame);
        resumeButton.onClick.AddListener(ResumeGame);
        returnButton.onClick.AddListener(BackToTitle);
        
        if (gameManager != null)
        {
            gameManager.IsPausedChanged += OnIsPausedChanged;
            gameManager.IsPauseAllowedChanged += OnIsPauseAllowedChanged;

        }
        OnIsPausedChanged();
    }

    private void OnDestroy()
    {
        
        if (gameManager != null)
        {
            gameManager.IsPausedChanged -= OnIsPausedChanged;
            gameManager.IsPauseAllowedChanged -= OnIsPauseAllowedChanged;

        }
    }
    
    // ======= Game Manager Messages ========

    private void OnIsPausedChanged()
    {
        ResolvePauseDisplays();
    }
    
    private void OnIsPauseAllowedChanged()
    {
        ResolvePauseDisplays();
    }
    
    // ======== Functionalities ========

    private void ResolvePauseDisplays()
    {
        if (gameManager.IsPauseAllowed)
        {
            if (gameManager.IsPaused)
            {
                ShowPauseButton(false);
                ShowPauseMenu(true);
            }
            else
            {
                ShowPauseButton(true);
                ShowPauseMenu(false);
            }
        }
        else
        {
            ShowPauseButton(false);
            ShowPauseMenu(false);
        }
    }
    
    private void ShowPauseButton(bool show)
    {
        if (_isPauseButtonShowing == show)
            return;
        _isPauseButtonShowing = show;

        if (show)
        {
            normalGroup.interactable = true;
            normalGroup.blocksRaycasts = true;
        }
        normalGroup.DOFade(show ? 1f : 0f, 0.3f).SetUpdate(true).OnComplete(() =>
        {
            if (!show)
            {
                normalGroup.interactable = false;
                normalGroup.blocksRaycasts = false;
            }
        });
    }
    
    private void ShowPauseMenu(bool show)
    {
        if (_isPauseMenuShowing == show)
            return;
        _isPauseMenuShowing = show;
        
        if (show)
        {
            pausedGroup.interactable = true;
            pausedGroup.blocksRaycasts = true;
        }
        pausedGroup.DOFade(show ? 1f : 0f, 0.3f).SetUpdate(true).OnComplete(() =>
        {
            if (!show)
            {
                pausedGroup.interactable = false;
                pausedGroup.blocksRaycasts = false;
            }
        });
    }
 
    private void PauseGame()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        gameManager.Pause();
    }

    private void ResumeGame()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        gameManager.Resume();
    }

    private void BackToTitle()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        gameManager.ReturnToTitle();
    }
}
