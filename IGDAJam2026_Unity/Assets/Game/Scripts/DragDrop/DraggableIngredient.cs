using UnityEngine;
using System; 
using UnityEngine.InputSystem ;

public class DraggableIngredient : MonoBehaviour
{
    [SerializeField] private IngredientData  IngredientData ;

   

    public event  Action<DraggableIngredient,Vector3,IngredientData>  OnDropped;
    public static event Action<DraggableIngredient> OnIngredientSpawned;

    private bool beingDragged ;
    private Rigidbody2D rb ;
    private Collider2D thisCollider ;

    public bool IsBeingDragged { get { return beingDragged; } }

   
    private void Start()
    {
        OnIngredientSpawned?.Invoke(this);
        thisCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        if (PointerInput.Instance != null)
        {
            PointerInput.Instance.OnPointerDown += HandleDown;
            PointerInput.Instance.OnPointerUp += HandleUp;
        }
    }

    private void OnDestroy()
    {
        if (PointerInput.Instance != null)
        {
            PointerInput.Instance.OnPointerDown -= HandleDown;
            PointerInput.Instance.OnPointerUp -= HandleUp;
        }
    }
    
    private void Update()
    {
       if(!beingDragged){return;}
        if(beingDragged){
            transform.position = PointerInput.Instance.PointerWorldPosition;
        } 
    }

    private void HandleDown (){
        if(beingDragged){return;}
        if(PointerInput.Instance.PointedCollider == thisCollider){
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

    public void Move(Vector3 movement) { // used only by conveyor belt
        rb.MovePosition(transform.position + movement);
    }
}
