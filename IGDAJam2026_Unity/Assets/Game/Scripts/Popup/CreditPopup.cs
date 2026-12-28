using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreditPopup : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text text;

    [Header("Settings")]
    [SerializeField] private Color positiveColour;
    [SerializeField] private Color negativeColour;
    
    public void SetupAndPlay(Vector3 position, int value, int yDirection)
    {
        gameObject.SetActive(true);
        
        transform.position = position;
        
        bool isPositive = value >= 0;
        value = Mathf.Abs(value);
        
        icon.color = isPositive ? positiveColour : negativeColour;

        text.text = $"{(isPositive ? '+' : '-')}{value}";
        text.color = isPositive ? positiveColour : negativeColour;
        
        Sequence show = DOTween.Sequence();
        show.Insert(0, rectTransform.DOAnchorPosY(rectTransform.anchoredPosition.y + 150f * yDirection, 0.8f).SetEase(Ease.OutQuad));
        show.Insert(0, rectTransform.DOScale(Vector3.one * 1.5f, 0.8f).SetEase(Ease.InQuad));
        show.Append(canvasGroup.DOFade(0, 0.5f).SetEase(Ease.InQuad)).OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }
}
