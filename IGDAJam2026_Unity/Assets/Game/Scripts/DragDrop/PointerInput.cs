using UnityEngine;
using System ;
using UnityEngine.InputSystem;

public class PointerInput : MonoBehaviour
{
    public static PointerInput Instance ;
    
    public Vector2 PointerPosition { get; private set ;}
    public bool IsPointerDown{ get ; private set ;}

    public event  Action  OnPointerDown;
    public event  Action  OnPointerUp ;

    private void Awake (){
        if (Instance == null ){
            Instance = this ;
        } else if (Instance != this){
            Destroy(this); 
        }

        DontDestroyOnLoad(this);
    }

    

    private void Update()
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
