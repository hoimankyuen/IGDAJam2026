using UnityEngine;

// A drop target being a blender, bin, etc.
public class IngredientDropTarget : MonoBehaviour 
{
    private  Collider2D TargetCollider ;
    private IngredientManager Manager ;

    private readonly Collider2D[] colliders = new Collider2D[10];
    
    private void Start()
    {
        Manager = IngredientManager.Instance;
        if (Manager != null ){
            Manager.RegisterDropTarget(this);
        }
        TargetCollider = GetComponent<Collider2D>();
    }
   
    
  
    public bool IsPointAboveTarget(Vector3 releasePoint){
        Vector2 releasePoint2D = new Vector2(releasePoint.x,releasePoint.y);
        int count = Physics2D.OverlapPoint(releasePoint2D, ContactFilter2D.noFilter, colliders);
        bool isColliding = false;
        for (int i = 0; i < count; i++) {
            isColliding |= colliders[i] == TargetCollider;
        }
        return isColliding;
    }


    public virtual void IngredientReceived(DraggableIngredient ingredient){
        ingredient.DespawnIngredient();
    }


}
