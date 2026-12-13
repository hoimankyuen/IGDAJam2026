using UnityEngine;

public class DraggableObject : MonoBehaviour
{
    private bool beingDragged;
    private Vector3 draggingOffset;

    protected Rigidbody2D rb;
    protected Collider2D thisCollider;

    public bool IsBeingDragged => beingDragged;
    
    protected virtual void Start()
    {
        thisCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        if (PointerInput.Instance != null)
        {
            PointerInput.Instance.OnPointerDown += HandleDown;
            PointerInput.Instance.OnPointerUp += HandleUp;
        }
    }

    protected virtual void OnDestroy()
    {
        if (PointerInput.Instance != null)
        {
            PointerInput.Instance.OnPointerDown -= HandleDown;
            PointerInput.Instance.OnPointerUp -= HandleUp;
        }
    }
    
    protected virtual void Update()
    {
        if(!beingDragged)
            return;
        
        if(beingDragged)
        {
            transform.position = PointerInput.Instance.PointerWorldPosition - draggingOffset;
        } 
    }

    private void HandleDown()
    {
        if (beingDragged)
            return;
        
        if (PointerInput.Instance.PointedCollider != thisCollider)
            return;
        
        beingDragged = true;
        draggingOffset = PointerInput.Instance.PointerWorldPosition - transform.position;
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void HandleUp()
    {
        if (!beingDragged)
            return;
        
        beingDragged = false;
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
        }

        Vector3 ReleasePosition = PointerInput.Instance.PointerWorldPosition;
        ReleasePosition.z = 0f;
        OnEndDrag(ReleasePosition);
    }
    
    protected virtual void OnEndDrag(Vector3 releasePosition) { }
}
