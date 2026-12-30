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
    [SerializeField] private GameObject popupPrefab;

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
        dayText.text = $"Day {(gameManager.InTutorial || gameManager.InEnding ? "-" : gameManager.Day)}";
    }

    private void OnTimeElapsedChanged()
    {
        int timeElapsed = Mathf.CeilToInt(gameManager.TimeElapsed);
        timeText.text = gameManager.InTutorial || gameManager.InEnding ? "--:--" : $"{(timeElapsed / 60):00}:{(timeElapsed % 60):00}";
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
            CreditPopup popup = Instantiate(popupPrefab, popupPrefab.transform.parent).GetComponent<CreditPopup>();
            popup.SetupAndPlay(popupPrefab.transform.position, difference, -1);
        }
        
        creditText.text = $"{(gameManager.InTutorial ? "-----" : creditManager.Credits)}";
        _previousCredits = creditManager.Credits;
    }
    
    private void OnCreditChangedSilent()
    {
        creditText.text = $"{(gameManager.InTutorial ? "-----" : creditManager.Credits)}";
        _previousCredits = creditManager.Credits;
    }
}
