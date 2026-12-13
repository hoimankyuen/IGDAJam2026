using System.Collections.Generic;
using MoonlightTools.MathTools;
using UnityEngine;

[System.Serializable]
public struct WeightedAppearanceData
{
    public Sprite Sprite;
    public float Weight;
}

public struct AppearanceResult
{
    public Sprite Head;
    public Sprite Body;
    public Sprite Eye;
    public Sprite HairFront;
    public Sprite HairBack;
    public Sprite Accessory;
}

[CreateAssetMenu(menuName = "Data/CustomerAppearanceData", fileName = "new CustomerAppearanceData")]
public class CustomerAppearanceData : ScriptableObject
{
    public List<WeightedRandomEntry<Sprite>> Heads;
    public List<WeightedRandomEntry<Sprite>> Bodies;
    public List<WeightedRandomEntry<Sprite>> Eyes;
    public List<WeightedRandomEntry<Sprite>> HairFronts;
    public List<WeightedRandomEntry<Sprite>> HairBacks;
    public List<WeightedRandomEntry<Sprite>> Accessories;

    public AppearanceResult GetRandomisedAppearance()
    {
        return new AppearanceResult
        {
            Head = WeightedRandom.Get(Heads),
            Body = WeightedRandom.Get(Bodies),
            Eye = WeightedRandom.Get(Eyes),
            HairFront = WeightedRandom.Get(HairFronts),
            HairBack = WeightedRandom.Get(HairBacks),
            Accessory = WeightedRandom.Get(Accessories)
        };
    }
}
