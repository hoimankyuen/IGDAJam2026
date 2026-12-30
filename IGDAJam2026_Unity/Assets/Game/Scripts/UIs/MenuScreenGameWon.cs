using MoonlightTools.AudioSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuScreenGameWon : MenuScreen
{
    [Header("Day End References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private CreditManager creditManager;
    
    [Header("Day End Components")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text customerText;
    [SerializeField] private TMP_Text sickText;
    
    [Space]
    [SerializeField] private TMP_Text balanceText;
    
    [Space]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button backButton;
    
    private void Start()
    {
        restartButton.onClick.AddListener(Restart);
        backButton.onClick.AddListener(Back);
    }
    
    protected override void OnBeforeShow()
    {
        int timeElapsed = Mathf.CeilToInt(gameManager.TotalTimeElapsed);
        timeText.text = $"Time used: {(timeElapsed / 60):00}:{(timeElapsed % 60):00}";
        customerText.text = $"Customers served: {customerManager.TotalCustomersServed}";
        sickText.text = $"Customers served: {customerManager.TotalSickCustomers}";

        balanceText.text = $"Latest balance: {creditManager.Credits}";
    }

    private void Restart()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        gameManager.Restart();
    }
    
    private void Back()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_ui_click");
        gameManager.ReturnToTitle();
    }
}
