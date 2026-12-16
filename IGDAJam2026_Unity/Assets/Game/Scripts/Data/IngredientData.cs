using UnityEngine;

public enum IngredientColour
{
    Red,
    Blue,
    Yellow,
    Other,
    None
}

public enum IngredientType
{
    SouringAgent,
    Sweetener,
    Fruit,
    Colouring
}

[CreateAssetMenu(menuName = "Data/IngredientData", fileName = "new IngredientData")]
public class IngredientData : ScriptableObject
{
    public string Name;
    public IngredientType Type;
    public IngredientColour Colour;
    public float Price;
    public bool CauseSickness;
    
    [Space]
    public Sprite Sprite;
    public GameObject Prefab;
}
