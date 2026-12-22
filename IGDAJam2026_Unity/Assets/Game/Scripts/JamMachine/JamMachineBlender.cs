using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MoonlightTools.AudioSystem;
using MoonlightTools.GeneralTools;
using UnityEngine;

public class JamMachineBlender : IngredientDropTarget
{
    [Header("References")] 
    [SerializeField] private JamMachine jamMachine;
    
    [Header("Components")]
    [SerializeField] private SpriteRenderer coverSpriteRenderer;
    [SerializeField] private SpriteRenderer bodySpriteRenderer;

    [Header("Settings")]
    [SerializeField] private Sprite emptySprite;
    [SerializeField] private Sprite filledSprite;
    [SerializeField] private bool defaultIsCovered;
    [SerializeField] private bool defaultIsFilled;

    public JamMachine JamMachine { get; private set; }

    public bool IsCovered { get; private set; }
    
    public bool IsFilled { get; private set; }
    
    private Coroutine _shakeCoroutine;
    
    // ======== Unity Message ========

    private void Awake()
    {
        SetToDefault();
    }
    
    // ======== Appearance ========

    private void RefreshAppearance()
    {
        coverSpriteRenderer.enabled = IsCovered;
        bodySpriteRenderer.sprite = IsFilled ? filledSprite : emptySprite;
    }
    
    // ======== Functionalities ========
    
    public void SetToDefault()
    {
        IsCovered = defaultIsCovered;
        IsFilled = defaultIsFilled;
        SetShaking(false);
        RefreshAppearance();
    }

    public void SetFilled(bool filled)
    {
        IsFilled = filled;
        RefreshAppearance();
    }
    
    public void SetCovered(bool covered)
    {
        IsCovered = covered;
        RefreshAppearance();
    }

    public override void IngredientReceived(DraggableIngredient ingredient ){
        jamMachine.AddIngredient(ingredient.Data);
        ingredient.DespawnIngredient();
        AudioManager.Instance.PlaySoundEffect("sfx_ing_into_hopper");
    }

    public void SetShaking(bool shaking)
    {
        if (shaking)
        {
            if (_shakeCoroutine != null)
                return;

            _shakeCoroutine = StartCoroutine(ShakingSequence());
        }
        else
        {
            if (_shakeCoroutine == null)
                return;
            
            StopCoroutine(_shakeCoroutine);
            _shakeCoroutine = null;
            
            transform.localEulerAngles = Vector3.zero;
        }
    }

    private IEnumerator ShakingSequence()
    {
        transform.localEulerAngles = Vector3.zero;
        while (true)
        {
            yield return CoroutineUtils.LerpWithTime(0.1f, t =>
            {
                transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(0, -2.5f, t));
            });
            yield return CoroutineUtils.LerpWithTime(0.2f, t =>
            {
                transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(-2.5f, 2.5f, t));
            });
            yield return CoroutineUtils.LerpWithTime(0.1f, t =>
            {
                transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(2.5f, 0f, t));
            });
        }
    }
}
