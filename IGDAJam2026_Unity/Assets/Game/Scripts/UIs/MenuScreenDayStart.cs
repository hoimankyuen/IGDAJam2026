using System.Collections;
using UnityEngine;

public class MenuScreenDayStart : MenuScreen
{
    [Header("Day Start Settings")]
    [SerializeField] private float showDuration;
    
    private void Start()
    {
        StartCoroutine(DelayedClose());
    }

    private IEnumerator DelayedClose()
    {
        yield return new WaitForSeconds(showDuration);
        Show(false);
    }
}
