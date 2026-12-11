using UnityEngine;
using System ;
using UnityEngine.InputSystem;

public class PointerInput : MonoBehaviour
{
    public Vector2 PointerPosition { get; private set ;}
    public bool IsPointerDown{ get ; private set ;}
    public event  Action  OnPointerDown;
    public event  Action  OnPointerUp ;

    

    void Update()
    {
        if(Pointer.current == null ){
            return;
        }

        PointerPosition = Pointer.current.position.ReadValue();
        IsPointerDown = Pointer.current.press.isPressed;

        if(Pointer.current.press.wasPressedThisFrame){
            OnPointerDown?.Invoke();
        }

        if(Pointer.current.press.wasReleasedThisFrame){
            OnPointerUp?.Invoke();
        }

        
    }
}
