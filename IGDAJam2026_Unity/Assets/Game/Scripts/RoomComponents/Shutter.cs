using DG.Tweening;
using UnityEngine;

public class Shutter : MonoBehaviour
{
    [SerializeField] private float closeDuration;   
    
    public void Close()
    {
        transform.DOLocalMoveY(0f, closeDuration).SetEase(Ease.OutBounce);
    }
}
