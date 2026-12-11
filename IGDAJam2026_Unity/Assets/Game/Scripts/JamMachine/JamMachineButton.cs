using UnityEngine;

public class JamMachineButton : MonoBehaviour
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
    [SerializeField] private bool defaultIsOn;
    [SerializeField] private bool defaultIsCovered;
    
    public JamMachine JamMachine { get; private set; }
    
    public bool IsOn { get; private set; }
    
    public bool IsCovered { get; private set; }
    
    // ======== Unity Message ========

    private void Awake()
    {
        SetToDefault();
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
        IsOn = defaultIsOn;
        IsCovered = defaultIsCovered;
        RefreshAppearance();
    }

    public void SetIsOn(bool isOn)
    {
        IsOn = isOn;
        RefreshAppearance();
    }
    
    public void SetCovered(bool covered)
    {
        IsCovered = covered;
        RefreshAppearance();
    }
}
