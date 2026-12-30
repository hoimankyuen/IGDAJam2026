using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MoonlightTools.AudioSystem;
using MoonlightTools.GeneralTools;
using MoonlightTools.SaveDataSystem;
using MoonlightTools.UIToolkit;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameManager : MonoBehaviourSingleton<GameManager>
{
    [Header("References (Actors)")] 
    [SerializeField] private List<JamMachine> jamMachines;
    [SerializeField] private JamManager jamManager;
    [SerializeField] private IngredientManager ingredientManager;
    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private CreditManager creditManager;
    [SerializeField] private NewsFeed newsFeed;
    [SerializeField] private Shutter shutter;

    [Header("References (UIs)")] 
    [SerializeField] private UIEffectFader uiEffectFader;
    [SerializeField] private MenuScreen dayStartScreen;
    [SerializeField] private MenuScreen dayEndScreen;
    [SerializeField] private MenuScreen gameCompleteScreen;
    [SerializeField] private MenuScreen gameOverScreen;
    [SerializeField] private MenuScreenTutorialText tutorialTextScreen;
    [SerializeField] private UIFocusingCircle uiFocusingCircle;
    [SerializeField] private Image alarmOverlay;
    [SerializeField] private GameObject blocker;

    [Header("Settings (General)")]
    [SerializeField] private int totalDays;
    [SerializeField] private int initialCredits;
    
    [Header("Settings (Tutorial)")]
    [SerializeField] private int tutorialCredits;
    [SerializeField] private Transform customerFocusPoint;
    [SerializeField] private Transform ingredientFocusPoint;
    [SerializeField] private Transform fastForwardFocusPoint;
    [SerializeField] private Transform jamMachineFocusPoint;
    [SerializeField] private Transform blenderFocusPoint;
    [SerializeField] private Transform blenderModuleFocusPoint;
    [SerializeField] private Transform simmerModuleFocusPoint;
    [SerializeField] private Transform leverFocusPoint;
    [SerializeField] private Transform handFocusPoint;
    [SerializeField] private Transform creditFocusPoint;
    [SerializeField] private Transform binFocusPoint;
    
    public bool InTutorial { get; private set; }
    
    public bool InEnding { get; private set; }
    
    public bool IsTutorialPaused { get; private set; }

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
        if (CrossSceneData.Instance.ShowTutorial)
        {
            // progress tutorial
            yield return TutorialProgress();
        }
        
        // initial setup
        int dayFrom = 1;
        if (CrossSceneData.Instance.FromContinue)
        {
            dayFrom = SaveDataManager.Instance.GetInt(SaveDataCategory.Shared, "Day");
            int totalCustomerServed = SaveDataManager.Instance.GetInt(SaveDataCategory.Shared, "TotalCustomerServed");
            int totalSickCustomers = SaveDataManager.Instance.GetInt(SaveDataCategory.Shared, "TotalSickCustomers");
            int credits = SaveDataManager.Instance.GetInt(SaveDataCategory.Shared, "Credits");
            customerManager.ResetTotalCustomersTo(totalCustomerServed, totalSickCustomers);
            creditManager.ResetWithCredits(credits);
        }
        else
        {
            customerManager.ResetTotalCustomersTo(0, 0);
            creditManager.ResetWithCredits(initialCredits);
        }
        
        // progress each day
        for (int day = dayFrom; day < totalDays + 1; day++)
        {
            yield return DayProgress(day);
            
            // game over
            if (creditManager.NoEnoughCredits)
            {
                yield return GameOverProgress();
                gameOverScreen.Show(true);
                ClearSaveData();
                yield break;
            }
        }
     
        // game complete
        yield return EndingProgress();
        gameCompleteScreen.Show(true);
        ClearSaveData();
    }
    
    // ======== Meta Progress (Tutorial) ========
    
    private IEnumerator TutorialProgress()
    {
        InTutorial = true;
        
        // resetting credits
        creditManager.ResetWithCredits(tutorialCredits, true);
        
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
        AudioManager.Instance.PlayMusicCrossFade($"music_day1");
        
        // done with day change
        uiEffectFader.FadeTo(0f, 1f);
        yield return new WaitForSeconds(1f);
        
        // show intro tutorial
        uiEffectFader.FadeTo(0.75f, 0.5f);
        yield return new WaitForSeconds(0.5f);
        yield return ShowTutorialText(
            "Welcome to your employee training at Jam-A-Licious!");
        yield return ShowTutorialText(
            "Being a Jam-A-Licious product distribution associate,\nyour task is to serve our valuable customers with our jam.");
        uiEffectFader.FadeTo(0f, 0.5f);
        yield return new WaitForSeconds(0.5f);
        
        // pre-warn customers
        yield return new WaitForSeconds(1f);
        customerManager.StartCustomerEntering();
        yield return new WaitForSeconds(2f);
        
        // main game
        IsPauseAllowed = true;
        IsPauseAllowedChanged?.Invoke();
        
        // start tutorial sequence
        uiEffectFader.FadeTo(0.75f, 0.5f);
        yield return new WaitForSeconds(0.5f);
        TutorialPause();
        
        // show customer intro
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, customerFocusPoint.position, 1024f);
        yield return ShowTutorialText(
            "Here are your customers.\nPay attention to <accent>what they are asking for</accent>, and serve them their desired jam.",
            "There are three types of jams and their respective colour:\nStrawberry - <accent1>Red</accent>\nApricot - <accent2>Yellow</accent>\nBlueberry - <accent3>Blue</accent>");
        yield return uiFocusingCircle.FocusOffCoroutine();

        // show ingredient intro
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, ingredientFocusPoint.position, 1536f);
        yield return ShowTutorialText(
            "These are the <accent>ingredients</accent> for making the jam.",
            "Our signature jam blend requires <accent>all</accent> of the followings qualities:",
            true);
        yield return ShowTutorialText("Some ingredients has more than one qualities\nso make sure not to use more than necessary.");
        yield return uiFocusingCircle.FocusOffCoroutine();
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, fastForwardFocusPoint.position,256f);
        yield return ShowTutorialText(
            "If you don't see the ingredients you want, you can always <accent>call for more</accent>.");
        yield return uiFocusingCircle.FocusOffCoroutine();
        
        yield return new WaitForSecondsRealtime(0.5f);
        
        // show jam machine intro
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, jamMachineFocusPoint.position, 786f);
        yield return ShowTutorialText(
            "This is our patented Jam-A-Licious all in one jam maker.\nIt is all you need for make our signature jam blend.",
            "Just follow these simple steps, and you will start making jam in no time!");
        yield return uiFocusingCircle.FocusOffCoroutine();
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, blenderFocusPoint.position, 256f);
        yield return ShowTutorialText(
            "First, pull all required <accent>ingredients</accent> here into the <accent>blender</accent>.",
            "Our blender blades are capable of breaking down the strongest of materials.");
        yield return uiFocusingCircle.FocusOffCoroutine();
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, blenderModuleFocusPoint.position, 256f);
        yield return ShowTutorialText(
                "Once all ingredients are acquired, <accent>turn on the blender</accent> to start blending.\nWait and turn it off until the progress indicator is at <accent4>green</accent>.");
        yield return uiFocusingCircle.FocusOffCoroutine();
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, simmerModuleFocusPoint.position, 482f);
        yield return ShowTutorialText(
            "After that, <accent>simmer the jam</accent> by heating the mixture on high heat, indicated by <accent5>orange</accent> on the thermostat.",
            "The jam is done when the progress indicator is again at <accent4>green</accent>,\n<accent>remember not to overcook</accent> the jam though or they will taste burnt.");
        yield return ShowTutorialText(
            "Jam need to be <accent>cooled</accent> before dispensing to customer.\nThis is indicated by <accent3>blue</accent> on the thermostat.");
        yield return uiFocusingCircle.FocusOffCoroutine();
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, handFocusPoint.position);
        yield return ShowTutorialText(
            "Once everything is done,\n<accent>drag the jam maker</accent> directly above the customer's <accent>hands</accent>...");
        yield return uiFocusingCircle.FocusOffCoroutine();
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, leverFocusPoint.position, 512f);
        yield return ShowTutorialText(
            "... and pull the <accent>lever</accent>!",
            "This will <accent>empty all jams</accent> in the machine, and the machine can be used again.");
        yield return uiFocusingCircle.FocusOffCoroutine();
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, binFocusPoint.position);
        yield return ShowTutorialText(
            "If you've <accent>made any mistakes</accent> during the process, you can instead dispense the jam anytime into the <accent>recycle chute</accent>.",
            "Everything that gone through it will be properly recycled, and that includes jam too.");
        yield return uiFocusingCircle.FocusOffCoroutine();
        
        yield return new WaitForSecondsRealtime(0.5f);
        
        // show credit intro
        yield return uiFocusingCircle.FocusOnCoroutine(Camera.main, new Vector3(-7.49f, 3.56f, 0f));
        yield return ShowTutorialText(
            "Remember using ingredients cost <accent>credits</accent>,\nwe will regretfully  <accent>terminate your employment</accent> if your have <accent>no credits</accent> left.",
            "Luckily our customer would not know if the jam is off.\nJust stick to the <accent>four qualities</accent> and everyone we be satisfied.\nHere's a reminder:"
            , true);
        yield return uiFocusingCircle.FocusOffCoroutine();
        
        yield return new WaitForSecondsRealtime(0.5f);

        yield return ShowTutorialText(
            "This is all you need to know as a new employee at Jam-A-Licious!",
            "Let's have a practice run with our health and safety volunteer here and see if you understand all that.");
        
        // stop tutorial sequence
        TutorialResume();
        uiEffectFader.FadeTo(0f, 0.5f);
        yield return new WaitForSeconds(0.5f);
        
        // continue on main game
        blocker.SetActive(false);
        while (customerManager.CustomersServed == 0)
        {
            while (!customerManager.NoMoreCustomersInQueue)
            {
                TotalTimeElapsed += Time.deltaTime;
                TimeElapsed += Time.deltaTime;
                TimeElapsedChanged?.Invoke();
                yield return null;
            }

            if (customerManager.CustomersServed == 0)
            {
                customerManager.ResetCustomersAsDay(0);
                yield return new WaitForSeconds(1f);
                customerManager.StartCustomerEntering();
                yield return new WaitForSeconds(2f);
            }
        }
       
        IsPauseAllowed = false;
        IsPauseAllowedChanged?.Invoke();
        blocker.SetActive(true);

        // show intro ending
        uiEffectFader.FadeTo(0.75f, 0.5f);
        yield return new WaitForSeconds(0.5f);
        yield return ShowTutorialText(
            "Congratulations, you've mastered the craft!");
        yield return ShowTutorialText(
            "This concludes our employee training.",
            "We look forward to see your excellent performance from tomorrow onwards.");
        uiEffectFader.FadeTo(0f, 0.5f);
        yield return new WaitForSeconds(0.5f);
        
        // prepare for day change
        uiEffectFader.FadeTo(1f, 1f);
        yield return new WaitForSeconds(2f);
        
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "TutorialWatched", 1);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "CanContinue", 1);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "Day", 1);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "TotalCustomerServed", 0);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "TotalSickCustomers", 0);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "Credits", initialCredits);
        SaveDataManager.Instance.Save(SaveDataCategory.Shared);
        
        InTutorial = false;
    }

    private IEnumerator ShowTutorialText(string line1Text, string line2Text = "", bool showIcons = false)
    {
        line1Text = line1Text
            .Replace("<accent>", "<color=#A08EAF>")
            .Replace("<accent1>", "<color=#AD5D5A>")
            .Replace("<accent2>", "<color=#ADA25A>")
            .Replace("<accent3>", "<color=#457DA9>")
            .Replace("<accent4>", "<color=#6AAD5A>")
            .Replace("<accent5>", "<color=#AA784F>")
            .Replace("</accent>", "</color>");
        line2Text = line2Text
            .Replace("<accent>", "<color=#A08EAF>")
            .Replace("<accent1>", "<color=#AD5D5A>")
            .Replace("<accent2>", "<color=#ADA25A>")
            .Replace("<accent3>", "<color=#457DA9>")
            .Replace("<accent4>", "<color=#6AAD5A>")
            .Replace("<accent5>", "<color=#AA784F>")
            .Replace("</accent>", "</color>");
        tutorialTextScreen.SetText(line1Text, line2Text, showIcons);
        tutorialTextScreen.Show(true);
        yield return new WaitUntil(() => !tutorialTextScreen.Transitioning);
        yield return new WaitUntil(() => Pointer.current.press.wasReleasedThisFrame);
        tutorialTextScreen.Show(false);
        yield return new WaitUntil(() => !tutorialTextScreen.Transitioning);
    }
    
    // ======== Meta Progress (Normal Day) ========

    private IEnumerator DayProgress(int day)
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
        AudioManager.Instance.PlayMusicCrossFade($"music_day{Day}");
        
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
            uiEffectFader.FadeTo(1f, 1f);
            yield return new WaitForSeconds(2f);
        }
        
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "CanContinue", 1);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "Day", day + 1);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "TotalCustomerServed", customerManager.TotalCustomersServed);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "TotalSickCustomers", customerManager.TotalSickCustomers);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "Credits", creditManager.Credits);
        SaveDataManager.Instance.Save(SaveDataCategory.Shared);
    }

    private IEnumerator GameOverProgress()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_day_end_bell");

        Coroutine alarmCoroutine = StartCoroutine(AlarmSequence());
        customerManager.ExitAllCustomers();
        yield return new WaitForSeconds(0.5f);
        
        AudioManager.Instance.PlaySoundEffect("sfx_shutter_fall");
        shutter.Close();
        yield return new WaitForSeconds(1.5f);
        StopCoroutine(alarmCoroutine);
        alarmOverlay.enabled = false;
    }

    private IEnumerator AlarmSequence()
    {
        while (true)
        {
            alarmOverlay.enabled = true;
            yield return new WaitForSeconds(0.3f);
            alarmOverlay.enabled = false;
            yield return new WaitForSeconds(0.3f);
        }
    }
    
    // ======== Meta Progress (Endings) ========

    private IEnumerator EndingProgress()
    {
        InEnding = true;
        
         // resetting day time
        Day = 6;
        DayChanged?.Invoke();

        TimeElapsed = 0f;
        TimeElapsedChanged?.Invoke();
        
        // reset systems
        foreach (JamMachine jamMachine in jamMachines)
        {
            jamMachine.ResetMachineForDay();
            jamMachine.ResetPosition();
        }

        jamManager.ResetJams();
        ingredientManager.ResetIngredientsAsDay(6);
        customerManager.ResetCustomersAsDay(6);
        newsFeed.ResetNewsFeedAsDay(6);

        // change music
        AudioManager.Instance.PlayMusicCrossFade($"music_day5");
        
        // done with day change
        uiEffectFader.FadeTo(0f, 1f);
        yield return new WaitForSeconds(1f);

        // pre-warn customers
        yield return new WaitForSeconds(1f);
        customerManager.StartCustomerEntering();
        yield return new WaitForSeconds(2f);
        
        // wait
        while (!customerManager.NoMoreCustomersInQueue)
        {
            TotalTimeElapsed += Time.deltaTime;
            TimeElapsed += Time.deltaTime;
            TimeElapsedChanged?.Invoke();
            yield return null;
        }
        
        InEnding = false;
    }
    
    // ======== Pausing ========

    private void TutorialPause()
    {
        IsTutorialPaused = true;
        Time.timeScale = IsPaused || IsTutorialPaused ? 0f : 1f;
    }

    private void TutorialResume()
    {
        IsTutorialPaused = false;
        Time.timeScale = IsPaused || IsTutorialPaused ? 0f : 1f;
    }

    public void Pause()
    {
        if (!IsPauseAllowed)
            return;
        
        IsPaused = true;
        Time.timeScale = IsPaused || IsTutorialPaused ? 0f : 1f;
        IsPausedChanged?.Invoke();
    }
    
    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = IsPaused || IsTutorialPaused ? 0f : 1f;
        IsPausedChanged?.Invoke();
    }
    
    // ======== Saving ========

    private void ClearSaveData()
    {
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "CanContinue", 0);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "Day", 0);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "TotalCustomerServed", 0);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "TotalSickCustomers", 0);
        SaveDataManager.Instance.SetInt(SaveDataCategory.Shared, "Credits", 0);
        SaveDataManager.Instance.Save(SaveDataCategory.Shared);
    }
    
    // ======== Quitting ========

    public void Restart()
    {
        DOTween.KillAll();
        
        Time.timeScale = 1f;
        CrossSceneData.Instance.ShowTutorial = true;
        SceneLoadingManager.Instance.GotoGame();
    }
    
    public void ReturnToTitle()
    {
        DOTween.KillAll();
        
        Time.timeScale = 1f;
        SceneLoadingManager.Instance.GotoMainMenu();
    }
}
