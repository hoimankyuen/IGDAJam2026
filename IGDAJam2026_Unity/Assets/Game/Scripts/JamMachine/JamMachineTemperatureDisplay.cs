using MoonlightTools.MathTools;
using UnityEngine;

public class JamMachineTemperatureDisplay : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer pin;
    [SerializeField] private SpriteRenderer normalArea;
    [SerializeField] private SpriteRenderer coldArea;

    [Header("Settings")]
    [SerializeField] private RangedFloat heightRange;
    
    // ======== Appearance ========

    public void SetProgress(float progress)
    {
        pin.transform.localPosition = Vector3.up * heightRange.Lerp(progress);
    }

    public void SetPercentages(float hotPosition, float coldPosition)
    {
        normalArea.transform.localScale = new Vector3(normalArea.transform.localScale.x, hotPosition, normalArea.transform.localScale.z);
        coldArea.transform.localScale = new Vector3(coldArea.transform.localScale.x, coldPosition, coldArea.transform.localScale.z);
    }
}
