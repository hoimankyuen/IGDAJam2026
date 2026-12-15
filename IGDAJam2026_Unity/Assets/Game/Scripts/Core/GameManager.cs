using System;
using System.Collections;
using System.Collections.Generic;
using MoonlightTools.GeneralTools;
using UnityEngine;

public class GameManager : MonoBehaviourSingleton<GameManager>
{
    [Header("References")]
    [SerializeField] private List<JamMachine> jamMachines;
    [SerializeField] private JamManager jamManager;
    [SerializeField] private IngredientManager ingredientManager;
    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private CreditManager creditManager;

    [Header("Settings")]
    [SerializeField] private int totalDays;
    [SerializeField] private int initialCredits;
    //[SerializeField] private int tutorialCredits;
    
    public int Day { get; private set; }
    public event Action DayChanged;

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
        while (!creditManager.NoEnoughCredits && !customerManager.NoMoreCustomersInQueue)
        {
            TimeElapsed += Time.deltaTime;
            yield return null;
        }
        
        // scoring
        // TODO

        yield return null;
    }
}
