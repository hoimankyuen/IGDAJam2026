using MoonlightTools.AudioSystem;
using System;
using UnityEngine;

public class BeltButton : WorldPressableObject
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer buttonSpriteRenderer;
    
    [Header("Settings")]
    [SerializeField] private Sprite buttonOffSprite;
    [SerializeField] private Sprite buttonOnSprite;

    public event Action Pressed;
    public event Action Released;
    
    // ======== Pressable Overrides ========
    
    protected override void OnPressed()
    {
        buttonSpriteRenderer.sprite = buttonOnSprite;
        Pressed?.Invoke();
        
        AudioManager.Instance.PlaySoundEffect("sfx_belt_button_press");
    }

    protected override void OnReleased()
    {
        buttonSpriteRenderer.sprite = buttonOffSprite;
        Released?.Invoke();
    }
}
