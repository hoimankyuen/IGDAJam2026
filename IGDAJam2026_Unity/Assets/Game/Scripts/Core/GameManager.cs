using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MoonlightTools.AudioSystem;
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
    [SerializeField] private NewsFeed newsFeed;
    
    [Space]
    [SerializeField] private UIEffectFader uiEffectFader;
    [SerializeField] private MenuScreen dayStartScreen;
    [SerializeField] private MenuScreen dayEndScreen;
    [SerializeField] private MenuScreen gameCompleteScreen;
    [SerializeField] private MenuScreen gameOverScreen;

    [Space]
    [SerializeField] private GameObject blocker;

    [Header("Settings")]
    [SerializeField] private int totalDays;
    [SerializeField] private int initialCredits;
    [SerializeField] private int tutorialCredits;

    public bool IsPauseAllowed { get; private set; }
    public event Action IsPauseAllowedChanged;
    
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
        // tutorial setup
        //creditManager.ResetWithCredits(tutorialCredits);
        
        // progress tutorial
        //yield return TutorialProgress();
        
        // initial setup
        creditManager.ResetWithCredits(initialCredits);
        
        // progress each day
        for (int i = 0; i < totalDays; i++)
        {
            yield return DayProgress(i, i >= totalDays - 1);
            if (creditManager.NoEnoughCredits)
            {
                gameOverScreen.Show(true);
                yield break;
            }
        }
        
        // game complete
        gameCompleteScreen.Show(true);
    }

    private IEnumerator TutorialProgress()
    {
        // resetting day time
        Day = 0;
        DayChanged?.Invoke();

        TimeElapsed = 0f;
        TimeElapsedChanged?.Invoke();

        AudioManager.Instance.PlaySoundEffect("sfx_day_end_bell");

        // reset systems
        foreach (JamMachine jamMachine in jamMachines)
        {
            jamMachine.ResetMachineForDay();
            jamMachine.ResetPosition();
        }

        jamManager.ResetJams();
        ingredientManager.ResetIngredientsAsDay(0);
        customerManager.ResetCustomersAsDay(0);
        newsFeed.ResetNewsFeedAsDay(0);

        // change music
        AudioManager.Instance.PlayMusicCrossFade($"music_day{Day + 1}");
        
        // done with day change
        uiEffectFader.FadeTo(0f, 1f);
        yield return new WaitForSeconds(1f);

        // show day
        dayStartScreen.Show(true);
        yield return new WaitUntil(() => !dayStartScreen.Showing);

        // pre-warn customers
        yield return new WaitForSeconds(1f);
        customerManager.StartCustomerEntering();
        yield return new WaitForSeconds(2f);
        
        // main game
        IsPauseAllowed = true;
        IsPauseAllowedChanged?.Invoke();
        blocker.SetActive(false);
        while (!creditManager.NoEnoughCredits && !customerManager.NoMoreCustomersInQueue)
        {
            TotalTimeElapsed += Time.deltaTime;
            TimeElapsed += Time.deltaTime;
            TimeElapsedChanged?.Invoke();
            yield return null;
        }
        IsPauseAllowed = false;
        IsPauseAllowedChanged?.Invoke();
        blocker.SetActive(true);

        if (!creditManager.NoEnoughCredits)
        {
            // scoring
            yield return new WaitForSeconds(1f);
            dayEndScreen.Show(true);
            yield return new WaitUntil(() => !dayEndScreen.Showing);
            creditManager.FinaliseCredits();
            yield return new WaitForSeconds(0.5f);
        }
    }

    private IEnumerator DayProgress(int day, bool lastDay)
    {
        // resetting day time
        Day = day;
        DayChanged?.Invoke();

        TimeElapsed = 0f;
        TimeElapsedChanged?.Invoke();

        AudioManager.Instance.PlaySoundEffect("sfx_day_end_bell");

        // reset systems
        foreach (JamMachine jamMachine in jamMachines)
        {
            jamMachine.ResetMachineForDay();
            jamMachine.ResetPosition();
        }

        jamManager.ResetJams();
        ingredientManager.ResetIngredientsAsDay(day);
        customerManager.ResetCustomersAsDay(day);
        newsFeed.ResetNewsFeedAsDay(day);

        // change music
        AudioManager.Instance.PlayMusicCrossFade($"music_day{Day + 1}");
        
        // done with day change
        uiEffectFader.FadeTo(0f, 1f);
        yield return new WaitForSeconds(1f);

        // show day
        dayStartScreen.Show(true);
        yield return new WaitUntil(() => !dayStartScreen.Showing);

        // pre-warn customers
        yield return new WaitForSeconds(1f);
        customerManager.StartCustomerEntering();
        yield return new WaitForSeconds(2f);
        
        // main game
        IsPauseAllowed = true;
        IsPauseAllowedChanged?.Invoke();
        blocker.SetActive(false);
        while (!creditManager.NoEnoughCredits && !customerManager.NoMoreCustomersInQueue)
        {
            TotalTimeElapsed += Time.deltaTime;
            TimeElapsed += Time.deltaTime;
            TimeElapsedChanged?.Invoke();
            yield return null;
        }
        IsPauseAllowed = false;
        IsPauseAllowedChanged?.Invoke();
        blocker.SetActive(true);

        if (!creditManager.NoEnoughCredits)
        {
            // scoring
            yield return new WaitForSeconds(1f);
            dayEndScreen.Show(true);
            yield return new WaitUntil(() => !dayEndScreen.Showing);
            creditManager.FinaliseCredits();
            yield return new WaitForSeconds(0.5f);

            // prepare for day change
            if (!lastDay)
            {
                uiEffectFader.FadeTo(1f, 1f);
                yield return new WaitForSeconds(1f);
            }
        }
    }

    // ======== Pausing ========

    public void Pause()
    {
        if (!IsPauseAllowed)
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
        DOTween.KillAll();
        
        Time.timeScale = 1f;
        SceneLoadingManager.Instance.GotoGame();
    }
    
    public void ReturnToTitle()
    {
        DOTween.KillAll();
        
        Time.timeScale = 1f;
        SceneLoadingManager.Instance.GotoMainMenu();
    }
}
