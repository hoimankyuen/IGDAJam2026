using System.Collections;
using MoonlightTools.GeneralTools;
using MoonlightTools.MathTools;
using UnityEngine;

public class JamMachineOverlay : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("SettingS")]
    [SerializeField] private Color hideColour;
    [SerializeField] private Color showColour;
    
    private Coroutine _blinkCoroutine;
    
    // ======== Unity Message =======

    private void Awake()
    {
        spriteRenderer.color = hideColour;
    }
    
    // ======== Functionalities ========

    public void StartBlinking()
    {
        if (_blinkCoroutine != null)
            return;

        _blinkCoroutine = StartCoroutine(BlinkSequence());
    }

    public void StopBlinking()
    {
        if (_blinkCoroutine == null) 
            return;
        
        StopCoroutine(_blinkCoroutine);
        _blinkCoroutine = null;
            
        spriteRenderer.color = hideColour;
    }

    private IEnumerator BlinkSequence()
    {
        while (true)
        {
            yield return CoroutineUtils.LerpWithTime(0.4f, t => { spriteRenderer.color = Color.Lerp(hideColour, showColour, t); });
            yield return CoroutineUtils.LerpWithTime(0.4f, t => { spriteRenderer.color = Color.Lerp(showColour, hideColour, t); });

        }
    }
}
