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
        }
    }
    
    // ======== Appearance ========

    private void OnDayChanged()
    {
        dayText.text = $"Day {gameManager.Day + 1}";
    }

    private void OnTimeElapsedChanged()
    {
        int timeElapsed = Mathf.CeilToInt(gameManager.TimeElapsed);
        timeText.text = $"{(timeElapsed / 60):00}:{(timeElapsed % 60):00}";
    }

    private void OnCustomerServedChanged()
    {
        customerText.text = $"{customerManager.CustomerServed}";
    }

    private void OnCreditChanged()
    {
        creditText.text = $"{creditManager.Credits}";
    }
}
