using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public abstract class WorldPressableObject : MonoBehaviour
{
    [Header("Pressable Components")]
    [SerializeField] private Collider2D buttonCollider;

    public bool IsPressed { get; private set; }
    
    // ======== Unity Messages ========

    protected virtual void Start()
    {
        if (PointerInput.Instance != null)
        {
            PointerInput.Instance.OnPointerDown += OnPointerDown;
            PointerInput.Instance.OnPointerUp += OnPointerUp;
        }
    }

    protected virtual void OnDestroy()
    {
        if (PointerInput.Instance != null)
        {
            PointerInput.Instance.OnPointerDown -= OnPointerDown;
            PointerInput.Instance.OnPointerUp -= OnPointerUp;
        }
    }

    private void Update()
    {
        CheckForPointerLeaving();
    }
    
    // ======== Point Input Messages ========

    private void OnPointerDown()
    {
        if (PointerInput.Instance.PointedCollider == buttonCollider)
        {
            IsPressed = true;
            OnPressed();
        }
    }
    
    private void OnPointerUp()
    {
        if (IsPressed)
        {
            IsPressed = false;
            OnReleased();
        }
    }

    private void CheckForPointerLeaving()
    {
        if (!IsPressed)
            return;

        if (PointerInput.Instance.PointedCollider != buttonCollider)
        {
            IsPressed = false;
            OnReleased();
        }
    }
    
    // ======== Pressable Messages ========
    
    protected abstract void OnPressed();

    protected abstract void OnReleased();
}
