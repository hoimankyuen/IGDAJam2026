using UnityEngine;
using System; 
using UnityEngine.InputSystem ;

// A drop target being a blender, bin, etc.
public class DropTarget : MonoBehaviour 
{
    public Collider2D TargetCollider ;
   
    void Start()
    {
        TargetCollider = GetComponent<Collider2D>();
    }
   
    
    // Meant to check if the releasePoint of ingredient was above drop target.
    // However, keeps returning false not sure why?.
    public bool IsPointAboveTarget(Vector3 releasePoint){
        Vector2 releasePoint2D = new Vector2(releasePoint.x,releasePoint.y);
        Collider2D pointerCollider = Physics2D.OverlapPoint(releasePoint2D);
        if(TargetCollider == pointerCollider){
            return true ;
        } else {
            Debug.Log("false");
            return false ;
        }
    }


}
