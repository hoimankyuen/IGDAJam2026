using System.Collections.Generic;
using UnityEngine;

public enum IngredientFlavour
{
    None,
    Sweet,
    Sour,
    Salty,
    Savoury,
    Bitter
}

public enum IngredientColour
{
    Clear,
    Red,
    Orange,
    Yellow,
    Green,
    Blue,
    Purple,
    White,
    Black
}

public enum IngredientType
{
    Food,
    Junk,
    Supplement
}

[CreateAssetMenu(menuName = "Data/IngredientData", fileName = "new IngredientData")]
public class IngredientData : ScriptableObject
{
    public string Name;
    public IngredientType Type;
    public bool CauseSickness;
    public List<IngredientColour> Colours;
    public List<IngredientFlavour> Flavours;
    public float Price;
    
    [Space]
    public Sprite Sprite;
    public GameObject Prefab;
}
