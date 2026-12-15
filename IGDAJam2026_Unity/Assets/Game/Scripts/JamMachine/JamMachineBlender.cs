using UnityEngine;

public class JamMachineBlender : IngredientDropTarget
{
    [Header("References")] 
    [SerializeField] private JamMachine jamMachine;
    
    [Header("Components")]
    [SerializeField] private SpriteRenderer coverSpriteRenderer;
    
    [Space]
    [SerializeField] private bool defaultIsCovered;

    public JamMachine JamMachine { get; private set; }

    public bool IsCovered { get; private set; }
    
    // ======== Unity Message ========

    private void Awake()
    {
        SetToDefault();
    }
    
    // ======== Appearance ========

    private void RefreshAppearance()
    {
        coverSpriteRenderer.enabled = IsCovered;
    }
    
    // ======== Functionalities ========
    
    public void SetToDefault()
    {
        IsCovered = defaultIsCovered;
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
