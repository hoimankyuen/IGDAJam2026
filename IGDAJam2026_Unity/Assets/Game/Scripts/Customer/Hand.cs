using DG.Tweening;
using UnityEngine;

public class Hand : MonoBehaviour
{
    [Header("Components")] 
    [SerializeField] private SpriteRenderer frontRenderer;
    [SerializeField] private SpriteRenderer backRenderer;

    // ======== Unity Events ========

    private void Start()
    {
        SetAlpha(0f);
    }
    
    // ======== Appearance ========
    
    private void SetAlpha(float alpha)
    {
        Color c = Color.white;
        c.a = alpha;

        frontRenderer.color = c;
        backRenderer.color = c;
    }

    // ======== Functionalities ========

    public void Show()
    {
        DOTween.To(() => frontRenderer.color.a, SetAlpha, 1f, 0.5f);
    }

    public void Hide()
    {
        DOTween.To(() => frontRenderer.color.a, SetAlpha, 0f, 0.5f);

    }
}
