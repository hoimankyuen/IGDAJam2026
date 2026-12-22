using System;
using MoonlightTools.AudioSystem;
using UnityEngine;

public class JamMachineLever : WorldPressableObject
{
    [Header("References")] 
    [SerializeField] private JamMachine jamMachine;
    
    [Header("Components")]
    [SerializeField] private SpriteRenderer buttonSpriteRenderer;
    
    [Header("Settings")] 
    [SerializeField] private Sprite buttonOnSprite;
    [SerializeField] private Sprite buttonOffSprite;
    
    public JamMachine JamMachine { get; private set; }
    
    public bool IsPulled { get; private set; }
    public event Action IsPulledChanged;
    
    
    // ======== Unity Message ========

    private void Awake()
    {
        SetToDefault();
    }
    
    // ======== Pressable Overrides ========
    
    protected override void OnPressed()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_lever_pull");
        SetIsPulled();
    }
    
    protected override void OnReleased()
    {
    }
    
    // ======== Appearance ========

    private void RefreshAppearance()
    {
        buttonSpriteRenderer.sprite = IsPulled ? buttonOnSprite : buttonOffSprite;
    }
    
    // ======== Functionalities ========
    
    public void SetToDefault()
    {
        IsPulled = false;
        IsPulledChanged?.Invoke();

        RefreshAppearance();
    }

    public void SetIsPulled()
    {
        IsPulled = true;
        IsPulledChanged?.Invoke();

        RefreshAppearance();
    }
    
}
