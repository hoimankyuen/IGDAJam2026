using DG.Tweening;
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
    
    // ======== Unity Message ========

    private void Awake()
    {
        pauseButton.onClick.AddListener(PauseGame);
        resumeButton.onClick.AddListener(ResumeGame);
        returnButton.onClick.AddListener(BackToTitle);
        
        if (gameManager != null)
        {
            gameManager.IsPausedChanged += OnIsPausedChanged;
        }
        OnIsPausedChanged();
    }

    private void OnDestroy()
    {
        
        if (gameManager != null)
        {
            gameManager.IsPausedChanged -= OnIsPausedChanged;
        }
    }
    
    // ======= Game Manager Messages ========

    private void OnIsPausedChanged()
    {
        bool paused = gameManager.IsPaused;

        if (!paused)
        {
            normalGroup.interactable = true;
            normalGroup.blocksRaycasts = true;
        }
        normalGroup.DOFade(paused ? 0f : 1f, 0.3f).SetUpdate(true).OnComplete(() =>
        {
            if (paused)
            {
                normalGroup.interactable = false;
                normalGroup.blocksRaycasts = false;
            }
        });
        
        if (paused)
        {
            pausedGroup.interactable = true;
            pausedGroup.blocksRaycasts = true;
        }
        pausedGroup.DOFade(paused ? 1f : 0f, 0.3f).SetUpdate(true).OnComplete(() =>
        {
            if (!paused)
            {
                pausedGroup.interactable = false;
                pausedGroup.blocksRaycasts = false;
            }
        });

    }
    
    // ======== Functionalities ========

    private void PauseGame()
    {
        gameManager.Pause();
    }

    private void ResumeGame()
    {
        gameManager.Resume();
    }

    private void BackToTitle()
    {
        gameManager.ReturnToTitle();
    }
}
