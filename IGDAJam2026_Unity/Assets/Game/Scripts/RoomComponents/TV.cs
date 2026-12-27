using DG.Tweening;
using TMPro;
using UnityEngine;

public class TV : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private CreditManager creditManager;
    
    [Header("Components")]
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text customerText;
    [SerializeField] private TMP_Text creditText;

    [Space] 
    [SerializeField] private GameObject popupPrefab;
    [SerializeField] private Transform popupContainer;

    private int _previousCredits;
    
    // ======== Unity Messages ========

    private void Awake()
    {
        if (gameManager != null)
        {
            gameManager.DayChanged += OnDayChanged;
            gameManager.TimeElapsedChanged += OnTimeElapsedChanged;
        }

        if (customerManager != null)
        {
            customerManager.CustomerServedChanged += OnCustomerServedChanged;
        }

        if (creditManager != null)
        {
            creditManager.CreditsChanged += OnCreditChanged;
            creditManager.CreditsChangedSilent += OnCreditChangedSilent;

        }

        OnDayChanged();
        OnTimeElapsedChanged();
        OnCustomerServedChanged();
        OnCreditChanged();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.DayChanged -= OnDayChanged;
            gameManager.TimeElapsedChanged -= OnTimeElapsedChanged;
        }

        if (customerManager != null)
        {
            customerManager.CustomerServedChanged -= OnCustomerServedChanged;
        }

        if (creditManager != null)
        {
            creditManager.CreditsChanged -= OnCreditChanged;
            creditManager.CreditsChangedSilent -= OnCreditChangedSilent;

        }
    }
    
    // ======== Appearance ========

    private void OnDayChanged()
    {
        dayText.text = $"Day {(creditManager.InTutorial ? "-" : gameManager.Day)}";
    }

    private void OnTimeElapsedChanged()
    {
        int timeElapsed = Mathf.CeilToInt(gameManager.TimeElapsed);
        timeText.text = $"{(timeElapsed / 60):00}:{(timeElapsed % 60):00}";
    }

    private void OnCustomerServedChanged()
    {
        customerText.text = $"{customerManager.CustomersServed}";
    }

    private void OnCreditChanged()
    {
        int difference = creditManager.Credits - _previousCredits;

        if (difference != 0)
        {
            GameObject popup = Instantiate(popupPrefab, popupContainer);
            popup.GetComponentInChildren<TMP_Text>().text = $"{(Mathf.Sign(difference) > 0 ? '+' : '-')}{Mathf.Abs(difference)}";
            popup.gameObject.SetActive(true);
            RectTransform rectTransform = (RectTransform)popup.transform;
            CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>();
            
            Sequence show = DOTween.Sequence();
            show.Insert(0, rectTransform.DOAnchorPosY(rectTransform.anchoredPosition.y - 150f, 0.8f).SetEase(Ease.OutQuad));
            show.Insert(0, rectTransform.DOScale(Vector3.one * 1.5f, 0.8f).SetEase(Ease.InQuad));
            show.Append(canvasGroup.DOFade(0, 0.5f).SetEase(Ease.InQuad)).OnComplete(() =>
            {
                Destroy(popup.gameObject);
            });
        }
        
        creditText.text = $"{(creditManager.InTutorial ? "-----" : creditManager.Credits)}";
        _previousCredits = creditManager.Credits;
    }
    
    private void OnCreditChangedSilent()
    {
        creditText.text = $"{(creditManager.InTutorial ? "-----" : creditManager.Credits)}";
        _previousCredits = creditManager.Credits;
    }
}
