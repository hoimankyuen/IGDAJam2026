using UnityEngine;
using System ;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PointerInput : MonoBehaviour
{
    public static PointerInput Instance;
    
    private Camera mainCamera;
    private ContactFilter2D contactFilter;
    private ColliderArray2D colliderArray2D;

    public Vector2 PointerScreenPosition { get; private set; }
    public Vector3 PointerWorldPosition { get; private set; }
    public Collider2D PointedCollider { get; private set; }
    public bool IsPointerOnUI { get; private set; }
    public bool IsPointerDown{ get; private set; }
    
    public event  Action  OnPointerDown;
    public event  Action  OnPointerUp ;

    private void Awake (){
        if (Instance == null ){
            Instance = this;
        } else if (Instance != this){
            Destroy(this);
            return;
        }

        mainCamera = Camera.main;
        contactFilter = new ContactFilter2D
        {
            useTriggers = true
        };
        colliderArray2D = new ColliderArray2D();
    }
    
    private void OnDestroy()
    {
        if (Instance != this)
            return;
        
        Instance = null;
        colliderArray2D.Dispose();
    }
    
    private void Update()
    {
        if(Pointer.current == null ){
            return;
        }
        
        PointerScreenPosition = Pointer.current.position.ReadValue();
        Vector3 WorldPointerPos = mainCamera.ScreenToWorldPoint(PointerScreenPosition);
        WorldPointerPos.z = 0f;
        PointerWorldPosition = WorldPointerPos;
        colliderArray2D = Physics2D.OverlapPoint(PointerWorldPosition, contactFilter);
        PointedCollider = colliderArray2D.Length == 0 ? null : colliderArray2D[0];
        IsPointerDown = Pointer.current.press.isPressed;
        IsPointerOnUI = EventSystem.current.IsPointerOverGameObject();

        if(!IsPointerOnUI && Pointer.current.press.wasPressedThisFrame){
            OnPointerDown?.Invoke();
        }

        if(Pointer.current.press.wasReleasedThisFrame){
            OnPointerUp?.Invoke();
        }
    }
}
