using MoonlightTools.MathTools;
using UnityEngine;

public class JamMachineProgressDisplay : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer pin;
    [SerializeField] private SpriteRenderer doneArea;
    [SerializeField] private SpriteRenderer overArea;

    [Header("Settings")]
    [SerializeField] private RangedFloat angleRange;
    
    // ======== Appearance ========

    public void SetProgress(float progress)
    {
        pin.transform.localEulerAngles = Vector3.forward * angleRange.Lerp(progress);
    }

    public void SetPercentages(float donePercentage, float overPercentage)
    {
        doneArea.transform.localEulerAngles = Vector3.forward * angleRange.Lerp(donePercentage);
        overArea.transform.localEulerAngles = Vector3.forward * angleRange.Lerp(overPercentage);
    }
}
