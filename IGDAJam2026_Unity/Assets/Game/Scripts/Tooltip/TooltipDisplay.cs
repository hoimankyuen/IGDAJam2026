using DG.Tweening;
using MoonlightTools.GeneralTools;
using TMPro;
using UnityEngine;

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
    
    [Space]
    [SerializeField] private GameObject colourGroup;
    [SerializeField] private TMP_Text colourText;

    [Space]
    [SerializeField] private GameObject sweeteningGroup;
    [SerializeField] private TMP_Text sweeteningText;
    
    [Space]
    [SerializeField] private GameObject souringButton;
    [SerializeField] private TMP_Text souringText;

    [Space]
    [SerializeField] private GameObject priceGroup;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private GameObject priceSpacer;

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

    private void PopulateTooltip(DraggableIngredient ingredient)
    {
        IngredientData data = ingredient.Data;

        titleText.gameObject.SetActive(true);
        titleText.text = data.Name;
        titleSpacer.gameObject.SetActive(true);
        
        volumeGroup.gameObject.SetActive(data.Type == IngredientType.Fruit);
        
        colourGroup.gameObject.SetActive(data.Colour != IngredientColour.Other && data.Colour != IngredientColour.None);
        colourText.text = data.Colour switch
        {
            IngredientColour.Red => "Red",
            IngredientColour.Blue => "Blue",
            IngredientColour.Yellow => "Yellow",
            _ => "None"
        };
        
        sweeteningGroup.gameObject.SetActive(data.Type == IngredientType.Sweetener);
        sweeteningText.text = "Is sweetening";
        
        souringButton.gameObject.SetActive(data.Type == IngredientType.SouringAgent);
        souringText.text = "Is souring";
        
        priceGroup.gameObject.SetActive(true);
        priceText.text = data.Price.ToString();
        priceSpacer.gameObject.SetActive(true);

    }

    private void PopulateTooltip(JamMachine jamMachine)
    {
        titleText.gameObject.SetActive(true);
        titleText.text = jamMachine.IsEmpty ? "Empty" : "Jam in progress";
        titleSpacer.gameObject.SetActive(!jamMachine.IsEmpty);
        
        volumeGroup.gameObject.SetActive(jamMachine.CurrentHasVolume);
        
        colourGroup.gameObject.SetActive(jamMachine.CurrentIngredientColour != IngredientColour.None);
        colourText.text = jamMachine.CurrentIngredientColour switch
        {
            IngredientColour.Red => "Red",
            IngredientColour.Blue => "Blue",
            IngredientColour.Yellow => "Yellow",
            IngredientColour.Other => "Mixed",
            _ => "None"
        };
        
        sweeteningGroup.gameObject.SetActive(jamMachine.CurrentHasSweetening);
        sweeteningText.text = "Has sweetening";
        
        souringButton.gameObject.SetActive(jamMachine.CurrentHasSouring);
        souringText.text = "Has souring";
        
        priceGroup.gameObject.SetActive(false);
        priceText.text = "0";
        priceSpacer.gameObject.SetActive(false);
    }
}
