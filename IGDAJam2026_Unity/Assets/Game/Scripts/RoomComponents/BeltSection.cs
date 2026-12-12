using UnityEngine;

public class BeltSection : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    [Header("Settings")]
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private float beltAnimationSpeed;

    private bool _isMoving;

    private int _spriteIndex;
    private float _lastFrameTime;
    
    // ======== Unity Messages ========

    private void Awake()
    {
        SetRandomStartingIndex();
    }

    private void Update()
    {
        AnimateBelt();
    }

    // ======== Functionalities ========

    public void StartMoving(bool moving)
    {
        _isMoving = moving;
    }
    
    // ======== Appearance ========

    private void SetRandomStartingIndex()
    {
        _spriteIndex = Random.Range(0, sprites.Length);
        spriteRenderer.sprite = sprites[_spriteIndex];
    }
    
    private void AnimateBelt()
    {
        if (!_isMoving)
            return;
        
        if (Time.time - _lastFrameTime < 1f / beltAnimationSpeed)
            return;

        _spriteIndex++;
        if (_spriteIndex >= sprites.Length)
        {
            _spriteIndex = 0;
        }
        spriteRenderer.sprite = sprites[_spriteIndex];
        
        _lastFrameTime = Time.time;
    }

}
