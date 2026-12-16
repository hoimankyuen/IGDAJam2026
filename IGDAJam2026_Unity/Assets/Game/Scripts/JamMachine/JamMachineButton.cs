using MoonlightTools.AudioSystem;
using System;
using UnityEngine;

public class JamMachineButton : WorldPressableObject
{
    [Header("References")] 
    [SerializeField] private JamMachine jamMachine;
    
    [Header("Components")]
    [SerializeField] private SpriteRenderer buttonSpriteRenderer;
    [SerializeField] private SpriteRenderer coverSpriteRenderer;
    
    [Header("Settings")] 
    [SerializeField] private Sprite buttonOnSprite;
    [SerializeField] private Sprite buttonOffSprite;
    [SerializeField] private Sprite coverOnSprite;
    [SerializeField] private Sprite coverOffSprite;
    
    [Space]
    [SerializeField] private bool defaultIsCovered;
    
    public JamMachine JamMachine { get; private set; }
    
    public bool IsOn { get; private set; }
    public event Action IsOnChanged;
    
    public bool IsCovered { get; private set; }
    
    public event Action IsCoveredChanged;
    
    // ======== Unity Message ========

    private void Awake()
    {
        SetToDefault();
    }
    
    // ======== Pressable Overrides ========
    
    protected override void OnPressed()
    {
        if (IsCovered)
            return;
        if (gameObject.name == "Lever")
        {
            AudioManager.Instance.PlaySoundEffect("sfx_lever_pull");
        }
        else
        {
            AudioManager.Instance.PlaySoundEffect("sfx_machine_button_on");
        }

        SetIsOn(!IsOn);
    }

    protected override void OnReleased()
    {
        // do nothing as this is a toggle
        if (gameObject.name == "Lever")
        {
            AudioManager.Instance.PlaySoundEffect("sfx_lever_pull");
        }
        else
        {
            AudioManager.Instance.PlaySoundEffect("sfx_machine_button_off");
        }
    }
    
    // ======== Appearance ========

    private void RefreshAppearance()
    {
        buttonSpriteRenderer.sprite = IsOn ? buttonOnSprite : buttonOffSprite;
        
        if (coverSpriteRenderer != null && coverSpriteRenderer.gameObject.activeInHierarchy)
        {
            coverSpriteRenderer.sprite = IsCovered ? coverOnSprite : coverOffSprite;
        }
    }
    
    // ======== Functionalities ========
    
    public void SetToDefault()
    {
        IsOn = false;
        IsOnChanged?.Invoke();
        
        IsCovered = defaultIsCovered;
        IsCoveredChanged?.Invoke();

        RefreshAppearance();
    }

    public void SetIsOn(bool isOn)
    {
        IsOn = isOn;
        IsOnChanged?.Invoke();
        
        RefreshAppearance();
    }
    
    public void SetCovered(bool covered)
    {
        IsCovered = covered;
        IsCoveredChanged?.Invoke();

        if (IsCovered && IsOn)
        {
            IsOn = false;
            IsOnChanged?.Invoke();
        }

        RefreshAppearance();
    }
}
