using System.Collections;
using System.Collections.Generic;
using MoonlightTools.GeneralTools;
using UnityEngine;

public class MenuScreen : MonoBehaviour
{
    [Header("Menu Screen Components")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private List<CanvasGroup> contentCanvasGroups;
    
    [Header("Menu Screen Settings")] 
    [SerializeField] private float showHideDuration;
    [SerializeField] private float contentShowDuration;
    [SerializeField] private float contentShowInterval;

    public bool Showing { get; private set; }
    public bool Transitioning => _showCoroutine != null;

    private Coroutine _showCoroutine;
    private Coroutine _contentCoroutine;    
    
    // ======== Unity Messages ========

    private void Awake()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
    
    // ======== Functionalities ========

    public virtual void Show(bool show)
    {
        if (_showCoroutine != null)
        {
            StopCoroutine(_showCoroutine);
            _showCoroutine = null;
        }

        _showCoroutine = StartCoroutine(ShowSequence(show));
    }

    private IEnumerator ShowSequence(bool show)
    {
        if (show)
        {
            Showing = true;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            foreach (CanvasGroup contentCanvasGroup in contentCanvasGroups)
            {
                contentCanvasGroup.alpha = 0;
            }
        }
        
        yield return CoroutineUtils.LerpWithUnscaledTime(contentShowDuration, t =>
        {
            canvasGroup.alpha = show ? t : 1 - t;
        });
        if (show)
        {
            /*
            if (_contentCoroutine != null)
            {
                StopCoroutine(_contentCoroutine);
                _contentCoroutine = null;
            }
            _contentCoroutine = StartCoroutine(ShowContents());
            */
            yield return ShowContents();
            OnShow();
        }
        else
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            foreach (CanvasGroup contentCanvasGroup in contentCanvasGroups)
            {
                contentCanvasGroup.alpha = 0;
            }
            Showing = false;
        }
        
        _showCoroutine = null;
    }

    private IEnumerator ShowContents()
    {
        foreach (CanvasGroup contentCanvasGroup in contentCanvasGroups)
        {
            if (!contentCanvasGroup.gameObject.activeInHierarchy)
                continue;
            
            StartCoroutine(CoroutineUtils.LerpWithUnscaledTime(contentShowDuration, t =>
            {
                contentCanvasGroup.alpha = t;
            }));
            yield return new WaitForSecondsRealtime(contentShowInterval);
        }
    }

    protected virtual void OnShow() {}
}
