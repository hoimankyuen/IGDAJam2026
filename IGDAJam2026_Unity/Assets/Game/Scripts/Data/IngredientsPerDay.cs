using System.Collections.Generic;
using MoonlightTools.MathTools;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/IngredientDataPerDay", fileName = "new IngredientDataPerDay")]
public class IngredientDataPerDay : ScriptableObject
{
    public List<WeightedRandomEntry<IngredientData>> IngredientDatas;

    public int Count()
    {
        return IngredientDatas.Count;
    }
    
    public IngredientData GetNextIngredientData()
    {
        return WeightedRandom.Get(IngredientDatas);
    }
}
