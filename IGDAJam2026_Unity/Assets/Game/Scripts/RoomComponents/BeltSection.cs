using UnityEngine;

public class BeltSection : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    [Header("Settings")]
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private float distancePerFrame;

    private float _movingSpeed;
    
    private int _spriteIndex;
    private float _lastFrameTime;
    
    // ======== Unity Messages ========

    private void Awake()
    {
        SetStartingIndex();
    }

    private void Update()
    {
        AnimateBelt();
    }

    // ======== Functionalities ========

    public void SetMovingSpeed(float speed)
    {
        _movingSpeed = speed;
    }
    
    // ======== Appearance ========

    private void SetStartingIndex()
    {
        _spriteIndex = 0;
        spriteRenderer.sprite = sprites[0];
    }
    
    private void AnimateBelt()
    {
        float nextFrameTime = _movingSpeed <= 0 ? float.PositiveInfinity : distancePerFrame / _movingSpeed;
        
        if (Time.time - _lastFrameTime < nextFrameTime)
            return;

        do
        {
            _spriteIndex++;
            if (_spriteIndex >= sprites.Length)
            {
                _spriteIndex = 0;
            }

            _lastFrameTime += nextFrameTime;
        } 
        while (Time.time - _lastFrameTime >= nextFrameTime);
        
        spriteRenderer.sprite = sprites[_spriteIndex];
    }

}
