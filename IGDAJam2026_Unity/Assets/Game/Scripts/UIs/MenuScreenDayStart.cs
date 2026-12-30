using System.Collections;
using TMPro;
using UnityEngine;

public class MenuScreenDayStart : MenuScreen
{
    [Header("Day End References")]
    [SerializeField] private GameManager gameManager;
    
    [Header("Day Start Components")]
    [SerializeField] private TMP_Text dayText;
    
    [Header("Day Start Settings")]
    [SerializeField] private float showDuration;
    
    protected override void OnBeforeShow()
    {
        dayText.text = $"Day {gameManager.Day}";
    }
    
    protected override void OnShow()
    {
        StartCoroutine(DelayedClose());
    }

    private IEnumerator DelayedClose()
    {
        yield return new WaitForSeconds(showDuration);
        Show(false);
    }
}
