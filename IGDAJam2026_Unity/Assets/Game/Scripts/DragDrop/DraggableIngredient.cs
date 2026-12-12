using UnityEngine;
using System; 
using UnityEngine.InputSystem ;

public class DraggableIngredient : MonoBehaviour
{
    [SerializeField] private IngredientData  IngredientData ;

   

    public event  Action<DraggableIngredient,Vector3,IngredientData>  OnDropped;
    public static event Action<DraggableIngredient> OnIngredientSpawned;

    private Camera MainCamera ;
    private bool beingDragged ;
    private Rigidbody2D rb ;
    private Collider2D thisCollider ;

    public bool IsBeingDragged { get { return beingDragged; } }

   
    private void Start()
    {
        OnIngredientSpawned?.Invoke(this);
        thisCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        MainCamera = Camera.main ;

        PointerInput.Instance.OnPointerDown += HandleDown ;
        PointerInput.Instance.OnPointerUp += HandleUp ; 
        
    }

    
    private void Update()
    {
       if(!beingDragged){return;}
        if(beingDragged){
            Vector3 WorldPointerPos =  MainCamera.ScreenToWorldPoint(PointerInput.Instance.PointerPosition);
            WorldPointerPos.z = 0f ;
            transform.position = WorldPointerPos ;
        } 
    }

    private void HandleDown (){
        if(beingDragged){return;}
        Vector3 p =  MainCamera.ScreenToWorldPoint(PointerInput.Instance.PointerPosition);
        p.z = 0f ;
        Collider2D pointerCollider = Physics2D.OverlapPoint(p);
        if(pointerCollider != null && pointerCollider == thisCollider){
            beingDragged  = true ;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

    }

    private void HandleUp (){
        if(beingDragged){
            beingDragged = false;
            rb.bodyType =  RigidbodyType2D.Dynamic;
            Vector3 ReleasePosition = transform.position;
            ReleasePosition.z = 0f ;
            OnDropped?.Invoke(this,ReleasePosition,IngredientData);
        }
        
    }
}
