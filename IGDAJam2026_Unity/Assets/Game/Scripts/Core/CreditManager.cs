using System;
using MoonlightTools.GeneralTools;
using UnityEngine;

public class CreditManager : MonoBehaviourSingleton<CreditManager>
{
    
    public int Savings { get; private set; }
    
    public int Earnings { get; private set; }
    
    public int Expenses { get; private set; }
    
    public int Credits { get; private set; }
    public event Action CreditsChanged;
    public event Action CreditsChangedSilent;
    
    public bool NoEnoughCredits { get; private set; }
    
    public bool InTutorial { get; private set; }
    
    // ======== Resetting ========

    public void ResetWithCredits(int credits, bool inTutorial = false)
    {
        InTutorial = inTutorial;
        Credits = credits;
        CreditsChangedSilent?.Invoke();
    }

    // ======== Functionalities ========

    public void FinaliseCredits()
    {
        Savings = Credits;
        Earnings = 0;
        Expenses = 0;
    }
    
    public void ConsumeCredits(int credits)
    {
        Expenses += credits;
        Credits -= credits;
        if (Credits <= 0)
        {
            NoEnoughCredits = true;
        }
        CreditsChanged?.Invoke();
    }

    public void ReceiveCredits(int credits)
    {
        Earnings += credits;
        Credits += credits;
        CreditsChanged?.Invoke();
    }
}
