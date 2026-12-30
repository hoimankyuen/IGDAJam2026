using MoonlightTools.AudioSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuScreenDayEnd : MenuScreen
{
    [Header("Day End References")] [SerializeField]
    private GameManager gameManager;

    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private CreditManager creditManager;

    [Header("Day End Components")] [SerializeField]
    private TMP_Text dayText;

    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text customerText;
    [SerializeField] private TMP_Text sickText;

    [Space] [SerializeField] private TMP_Text savingText;
    [SerializeField] private TMP_Text earningText;
    [SerializeField] private TMP_Text expenseText;
    [SerializeField] private TMP_Text balanceText;

    [Space] [SerializeField] private Button continueButton;

    private void Start()
    {
        continueButton.onClick.AddListener(Continue);
    }
    
    protected override void OnBeforeShow()
    {
        dayText.text = $"Day {GameManager.Instance.Day} Completed";
        int timeElapsed = Mathf.CeilToInt(gameManager.TimeElapsed);
        timeText.text = $"Time used: {(timeElapsed / 60):00}:{(timeElapsed % 60):00}";
        customerText.text = $"Customers served: {customerManager.CustomersServed}";
        sickText.text = $"Customers served: {customerManager.SickCustomers}";

        savingText.text = $"Savings: {creditManager.Savings}";
        earningText.text = $"Earnings: {creditManager.Earnings}";
        expenseText.text = $"Expenses: {creditManager.Expenses}";
        balanceText.text = $"Latest balance: {creditManager.Credits}";
    }

    private void Continue()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        Show(false);
    }
}
