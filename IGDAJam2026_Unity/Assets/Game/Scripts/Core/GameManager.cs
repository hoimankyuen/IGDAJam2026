using System;
using System.Collections;
using System.Collections.Generic;
using MoonlightTools.GeneralTools;
using MoonlightTools.UIToolkit;
using UnityEngine;

public class GameManager : MonoBehaviourSingleton<GameManager>
{
    [Header("References")]
    [SerializeField] private List<JamMachine> jamMachines;
    [SerializeField] private JamManager jamManager;
    [SerializeField] private IngredientManager ingredientManager;
    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private CreditManager creditManager;
    
    [Space]
    [SerializeField] private UIEffectFader uiEffectFader;
    [SerializeField] private MenuScreen dayStartScreen;
    [SerializeField] private MenuScreen dayEndScreen;
    [SerializeField] private MenuScreen gameCompleteScreen;
    [SerializeField] private MenuScreen gameOverScreen;

    [Header("Settings")]
    [SerializeField] private int totalDays;
    [SerializeField] private int initialCredits;
    //[SerializeField] private int tutorialCredits;

    private bool _isPauseAllowed;
    
    public bool IsPaused { get; private set; }
    public event Action IsPausedChanged;
    
    public int Day { get; private set; }
    public event Action DayChanged;

    public float TotalTimeElapsed { get; private set; }
    
    public float TimeElapsed { get; private set; }
    public event Action TimeElapsedChanged;
    
    
    // ======== Unity Messages ========

    private void Start()
    {
        StartCoroutine(MetaProgress());
    }
    
    // ======== Meta Progress ========

    private IEnumerator MetaProgress()
    {
        // initial setup
        creditManager.ResetWithCredits(initialCredits);
        
        // progress each day
        for (int i = 0; i < totalDays; i++)
        {
            yield return DayProgress(i);
        }
    }

    private IEnumerator DayProgress(int day)
    {
        // resetting day time
        Day = day;
        DayChanged?.Invoke();

        TimeElapsed = 0f;
        TimeElapsedChanged?.Invoke();
        
        // reset systems
        foreach (JamMachine jamMachine in jamMachines)
        {
            jamMachine.ResetMachine();
            jamMachine.ResetPosition();
        }
        jamManager.ResetJams();
        ingredientManager.ResetIngredientsAsDay(day);
        customerManager.ResetCustomersAsDay(day);

        yield return new WaitForSeconds(1f);
        customerManager.StartCustomerEntering();
        
        // main game
        _isPauseAllowed = true;
        while (!creditManager.NoEnoughCredits && !customerManager.NoMoreCustomersInQueue)
        {
            TotalTimeElapsed += Time.deltaTime;
            TimeElapsed += Time.deltaTime;
            TimeElapsedChanged?.Invoke();
            yield return null;
        }
        _isPauseAllowed = false;
        
        // scoring
        // TODO
        
        

        creditManager.FinaliseCredits();
    }
    
    // ======== Pausing ========

    public void Pause()
    {
        if (!_isPauseAllowed)
            return;
        
        Time.timeScale = 0f;
        
        IsPaused = true;
        IsPausedChanged?.Invoke();
    }
    
    public void Resume()
    {
        Time.timeScale = 1f;
        
        IsPaused = false;
        IsPausedChanged?.Invoke();
    }
    
    // ======== Quitting ========

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneLoadingManager.Instance.GotoGame();
    }
    
    public void ReturnToTitle()
    {
        Time.timeScale = 1f;
        SceneLoadingManager.Instance.GotoMainMenu();
    }
}
