using System.Collections.Generic;
using UnityEngine;

public enum RequirementType
{
    Contains,
    Exclude,
    Only
}

[System.Serializable]
public class Requirement
{
    public RequirementType Type;
    public List<IngredientColour> Colours;
    public List<IngredientFlavour> Flavours;
    public List<IngredientData> Ingredients;
}

[CreateAssetMenu(menuName = "Data/RequestData", fileName = "new RequestData")]
public class RequestData : ScriptableObject
{
    [TextArea, Tooltip("Show accent using <accent></accent>")]
    public string Dialogue;
    public List<Requirement> Requirements;
}