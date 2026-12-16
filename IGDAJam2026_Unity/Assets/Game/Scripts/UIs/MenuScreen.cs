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

    private Coroutine _contentCoroutine;    
    
    // ======== Unity Events ========

    private void Start()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
    
    // ======== Functionalities ========

    public void Show(bool show)
    {
        if (show)
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            foreach (CanvasGroup contentCanvasGroup in contentCanvasGroups)
            {
                contentCanvasGroup.alpha = 0;
            }
        }
        canvasGroup.DOFade(show ? 1f : 0f, 0.3f).SetUpdate(true).OnComplete(() =>
        {
            if (!show)
            {
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
                foreach (CanvasGroup contentCanvasGroup in contentCanvasGroups)
                {
                    contentCanvasGroup.alpha = 0;
                }
            }
            else
            {
                if (_contentCoroutine != null)
                {
                    StopCoroutine(_contentCoroutine);
                    _contentCoroutine = null;
                }
                _contentCoroutine = StartCoroutine(ShowContents());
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
}
