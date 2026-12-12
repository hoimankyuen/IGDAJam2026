using UnityEngine;


[CreateAssetMenu(menuName = "Data/RequestData", fileName = "new RequestData")]
public class RequestData : ScriptableObject
{
    [TextArea, Tooltip("Show accent using <accent></accent>")]
    public string Dialogue;
    public IngredientColour IngredientColour;
    public bool RequireSouringAgent = true;
    public bool RequireSweetener = true;
    public bool RequireFruit = true;
}