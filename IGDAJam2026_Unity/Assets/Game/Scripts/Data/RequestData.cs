using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/RequestData", fileName = "new RequestData")]
public class RequestData : ScriptableObject
{
    [TextArea]
    public List<string> Dialogue;
    public string SatisfiedResponse = "...";
    public string HotResponse = "OWWW! That's hot!";
    public string IncompleteResponse = "What is this trash?";
    public string UnderBlendedResponse = "That's almost solid. Is this even blended?";
    public string OverBlendedResponse = "That's got not texture. How long did you blend it?";
    public string BurntResponse = "You burnt it!";
    public string WrongOrderResponse = "That's not what I ordered! It's the wrong colour.";

    [Space]
    public bool IsDialogueOnly;
    public float DialogueOnlyWait;
    
    [Space]
    public IngredientColour IngredientColour;
    public bool RequireSouringAgent = true;
    public bool RequireSweetener = true;
    public bool RequireFruit = true;
    [Space] 
    public GameObject AssociatedCustomer;
    public string AssociatedCustomerAudioName;
}