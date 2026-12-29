using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TooltipDisplay : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private RectTransform canvasRectTransform;
    
    [Header("Components")]
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private GameObject titleSpacer;
    
    [Space]
    [SerializeField] private GameObject volumeGroup;
    [SerializeField] private Image volumeIcon;
    [SerializeField] private TMP_Text volumeText;
    
    [Space]
    [SerializeField] private GameObject colourGroup;
    [SerializeField] private Image colourIcon;
    [SerializeField] private TMP_Text colourText;
    [Space]
    
    [SerializeField] private GameObject sweeteningGroup;
    [SerializeField] private Image sweeteningIcon;
    [SerializeField] private TMP_Text sweeteningText;
    
    [Space]
    [SerializeField] private GameObject souringButton;
    [SerializeField] private Image souringIcon;
    [SerializeField] private TMP_Text souringText;

    [Space]
    [SerializeField] private GameObject priceGroup;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private GameObject priceSpacer;

    [Header("Settings")] 
    [SerializeField] private JamColours jamColours;
    [SerializeField] private Color normalColor;
    [SerializeField] private Color missingColor;

    private int _xFlip = 1;
    private int _yFlip = 1;
    
    private Collider2D _lastDetectedCollider;
    private bool _tooltipAvailable;

    private bool _isShowing;
    
    // ======== Unity Messages ========
    
    private void Update()
    {
        MoveTooltipDisplay();
        DetectTooltipEnabledObjects();
        ResolveTooltipDisplay();
    }
    
    // ======== Functionalities ========

    private void MoveTooltipDisplay()
    {
        Vector2 pointerPosition = PointerInput.Instance.PointerScreenPosition;
        pointerPosition.x /= canvasRectTransform.localScale.x;
        pointerPosition.y /= canvasRectTransform.localScale.y;
        pointerPosition -= new Vector2(canvasRectTransform.rect.width / 2f, canvasRectTransform.rect.height / 2f);
        
        if (pointerPosition.x > canvasRectTransform.rect.width / 4f)
        {
            _xFlip = -1;
        }
        else if (pointerPosition.x < -canvasRectTransform.rect.width / 4f)
        {
            _xFlip = 1;
        }
        
        if (pointerPosition.y > canvasRectTransform.rect.height / 4f)
        {
            _yFlip = -1;
        }
        else if (pointerPosition.y < -canvasRectTransform.rect.height / 4f)
        {
            _yFlip = 1;
        }
        
        rectTransform.anchoredPosition = pointerPosition + new Vector2((rectTransform.rect.width / 2f - 50f) * _xFlip, (rectTransform.rect.height / 2f - 50f) * _yFlip);

    }
    
    private void DetectTooltipEnabledObjects()
    {
        Collider2D currentDetectedCollider = PointerInput.Instance.IsPointerOnUI ? null : PointerInput.Instance.PointedCollider;
        
        if (_lastDetectedCollider == currentDetectedCollider)
            return;
        
        _lastDetectedCollider = currentDetectedCollider;

        if (_lastDetectedCollider == null)
        {
            _tooltipAvailable = false;
            return;
        }
        
        DraggableIngredient ingredient = _lastDetectedCollider.gameObject.GetComponentInParent<DraggableIngredient>();
        if (ingredient != null)
        {
            PopulateTooltip(ingredient);
            _tooltipAvailable = true;
            return;
        }
        
        JamMachineButton jamMachineButton = _lastDetectedCollider.gameObject.GetComponentInParent<JamMachineButton>();
        if (jamMachineButton != null)
        {
            _tooltipAvailable = false;
            return;
        }
        
        JamMachine jamMachine = _lastDetectedCollider.gameObject.GetComponentInParent<JamMachine>();
        if (jamMachine != null)
        {
            PopulateTooltip(jamMachine);
            _tooltipAvailable = true;
            return;
        }
        
        _tooltipAvailable = false;
    }

    private void ResolveTooltipDisplay()
    {
        _isShowing = _tooltipAvailable && !PointerInput.Instance.IsPointerDown;
        canvasGroup.alpha = Mathf.Clamp01(canvasGroup.alpha + (1f / 0.3f) * (_isShowing ? 1f : -1f) * Time.deltaTime);
    }

    private Color GetColour(IngredientColour ingredientColour)
    {
        return ingredientColour switch
        {
            IngredientColour.None => missingColor,
            IngredientColour.Red => jamColours.Red,
            IngredientColour.Blue => jamColours.Blue,
            IngredientColour.Yellow => jamColours.Yellow,
            IngredientColour.Other => jamColours.Mixed,
            _ => jamColours.Mixed
        };
    }

    private string GetColourName(IngredientColour ingredientColour)
    {
        return ingredientColour switch
        {
            IngredientColour.None => "None",
            IngredientColour.Red => "Red",
            IngredientColour.Blue => "Blue",
            IngredientColour.Yellow => "Yellow",
            IngredientColour.Other => "Mixed",
            _ => "Mixed"
        };
    }

    private void PopulateTooltip(DraggableIngredient ingredient)
    {
        IngredientData data = ingredient.Data;

        titleText.gameObject.SetActive(true);
        titleText.text = data.Name;
        titleSpacer.gameObject.SetActive(true);
        
        volumeGroup.gameObject.SetActive(data.Type == IngredientType.Fruit);
        volumeIcon.color = normalColor;
        volumeText.color = normalColor;
        volumeText.text = "Has Volume";
        volumeText.fontStyle = FontStyles.Normal;
        
        colourGroup.gameObject.SetActive(data.Colour != IngredientColour.Other && data.Colour != IngredientColour.None);
        colourIcon.color = GetColour(data.Colour);
        colourText.color = GetColour(data.Colour);
        colourText.text = GetColourName(data.Colour);
        colourText.fontStyle = FontStyles.Normal;
        
        sweeteningGroup.gameObject.SetActive(data.Type == IngredientType.Sweetener);
        sweeteningIcon.color = normalColor;
        sweeteningText.color = normalColor;
        sweeteningText.text = "Is sweetening";
        sweeteningText.fontStyle = FontStyles.Normal;
        
        souringButton.gameObject.SetActive(data.Type == IngredientType.SouringAgent);
        souringIcon.color = normalColor;
        souringText.color = normalColor;
        souringText.text = "Is souring";
        sweeteningText.fontStyle = FontStyles.Normal;
        
        priceGroup.gameObject.SetActive(true);
        priceText.text = data.Price.ToString();
        priceSpacer.gameObject.SetActive(true);

    }

    private void PopulateTooltip(JamMachine jamMachine)
    {
        titleText.gameObject.SetActive(true);
        titleText.text = jamMachine.IsEmpty ? "Empty" : "Jam in progress";
        titleSpacer.gameObject.SetActive(true);
        
        volumeGroup.gameObject.SetActive(true);
        volumeIcon.color = jamMachine.CurrentHasVolume ? normalColor : missingColor;
        volumeText.color = jamMachine.CurrentHasVolume ? normalColor : missingColor;
        volumeText.text = jamMachine.CurrentHasVolume ? "Has Volume" : "No Volume";
        volumeText.fontStyle = jamMachine.CurrentHasVolume ? FontStyles.Normal : FontStyles.Strikethrough;
        
        colourGroup.gameObject.SetActive(true);
        colourIcon.color = GetColour(jamMachine.CurrentIngredientColour);
        colourText.color = GetColour(jamMachine.CurrentIngredientColour);
        colourText.text = GetColourName(jamMachine.CurrentIngredientColour);
        colourText.fontStyle = jamMachine.CurrentIngredientColour != IngredientColour.None ? FontStyles.Normal : FontStyles.Strikethrough;
        
        sweeteningGroup.gameObject.SetActive(true);
        sweeteningIcon.color = jamMachine.CurrentHasSweetening ? normalColor : missingColor;
        sweeteningText.color = jamMachine.CurrentHasSweetening ? normalColor : missingColor;
        sweeteningText.text = jamMachine.CurrentHasSweetening ? "Has sweetening" : "No sweetening";
        sweeteningText.fontStyle = jamMachine.CurrentHasSweetening ? FontStyles.Normal : FontStyles.Strikethrough;
        
        souringButton.gameObject.SetActive(true);
        souringIcon.color = jamMachine.CurrentHasSouring ? normalColor : missingColor;
        souringText.color = jamMachine.CurrentHasSouring ? normalColor : missingColor;
        souringText.text = jamMachine.CurrentHasSouring ? "Has souring" : "No souring";
        souringText.fontStyle = jamMachine.CurrentHasSouring ? FontStyles.Normal : FontStyles.Strikethrough;
        
        priceGroup.gameObject.SetActive(false);
        priceText.text = "0";
        priceSpacer.gameObject.SetActive(false);
    }
}
