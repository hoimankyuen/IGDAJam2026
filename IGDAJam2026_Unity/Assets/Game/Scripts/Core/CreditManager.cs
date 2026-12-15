using System;
using MoonlightTools.GeneralTools;
using UnityEngine;

public class CreditManager : MonoBehaviourSingleton<CreditManager>
{
    public int Credits { get; private set; }
    public event Action CreditsChanged;
    public event Action CreditsChangedSilent;
    
    public bool NoEnoughCredits { get; private set; }
    
    // ======== Resetting ========

    public void ResetWithCredits(int credits)
    {
        Credits = credits;
        CreditsChangedSilent?.Invoke();
    }

    // ======== Functionalities ========
    
    public void ConsumeCredits(int credits)
    {
        Credits -= credits;
        if (Credits <= 0)
        {
            NoEnoughCredits = true;
            Credits = 0;
        }
        CreditsChanged?.Invoke();
    }

    public void ReceiveCredits(int credits)
    {
        Credits += credits;
        CreditsChanged?.Invoke();
    }
}
