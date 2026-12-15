using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Data/RequestData", fileName = "new RequestData")]
public class RequestData : ScriptableObject
{
    [TextArea, Tooltip("Show accent using <accent></accent>")]
    public List<string> Dialogue;
    public string SatisfiedResponse = "...";
    public string HotResponse = "OWWW! That's hot!";
    public string DissatisfiedResponse = "What is this trash?";
    public IngredientColour IngredientColour;
    public bool RequireSouringAgent = true;
    public bool RequireSweetener = true;
    public bool RequireFruit = true;
    [Space]
    public GameObject AssociatedCustomer;
}