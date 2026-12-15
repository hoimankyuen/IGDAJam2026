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

    }
}
