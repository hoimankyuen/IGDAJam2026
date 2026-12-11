using UnityEngine;
using System; 
using UnityEngine.InputSystem ;

public class DraggableIngredient : MonoBehaviour
{
    public IngredientData  IngredientData ;
    public PointerInput PointerInput  ;
    public event  Action<DraggableIngredient,Vector3,IngredientData>  OnDropped;
    private Camera MainCamera ;
    public bool beingDragged ;
    private Rigidbody2D rb ;
    private Collider2D thisCollider ;

   
    void Start()
    {
        PointerInput  = FindAnyObjectByType<PointerInput>();
        thisCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        MainCamera = Camera.main ;
        PointerInput .OnPointerDown += HandleDown ;
        PointerInput .OnPointerUp += HandleUp ; 
        
    }

    
    void Update()
    {
       if(!beingDragged){return;}
        if(beingDragged){
            Vector3 WorldPointerPos =  MainCamera.ScreenToWorldPoint(PointerInput.PointerPosition);
            WorldPointerPos.z = 0f ;
            transform.position = WorldPointerPos ;
        } 
    }

    void HandleDown (){
        if(beingDragged){return;}
        Vector3 p =  MainCamera.ScreenToWorldPoint(PointerInput.PointerPosition);
        p.z = 0f ;
        Collider2D pointerCollider = Physics2D.OverlapPoint(p);
        if(pointerCollider != null && pointerCollider == thisCollider){
            beingDragged  = true ;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

    }

    void HandleUp (){
        if(beingDragged){
            beingDragged = false;
            rb.bodyType =  RigidbodyType2D.Dynamic;
            Vector3 ReleasePosition = transform.position;
            ReleasePosition.z = 0f ;
            OnDropped?.Invoke(this,ReleasePosition,IngredientData);
        }
        
    }
}
