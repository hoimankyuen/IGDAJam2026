using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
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
        canvasGroup.DOFade(show ? 1f : 0f, 0.3f).SetUpdate(true).OnComplete(() =>
        {
            if (show)
            {
                if (_contentCoroutine != null)
                {
                    StopCoroutine(_contentCoroutine);
                    _contentCoroutine = null;
                }
                _contentCoroutine = StartCoroutine(ShowContents());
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
        });
    }

    private IEnumerator ShowContents()
    {
        foreach (CanvasGroup contentCanvasGroup in contentCanvasGroups)
        {
            contentCanvasGroup.DOFade(1, contentShowDuration).SetUpdate(true);
            yield return new WaitForSecondsRealtime(contentShowInterval);
        }
    }

    protected virtual void OnShow() {}
}
