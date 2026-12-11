using UnityEngine;
using System.Collections.Generic;

// A drop target being a blender, bin, etc.
public class DropTarget : MonoBehaviour 
{
    public Collider2D TargetCollider ;

    private readonly Collider2D[] colliders = new Collider2D[10];
    
    void Start()
    {
        TargetCollider = GetComponent<Collider2D>();
    }
   
    
    // Meant to check if the releasePoint of ingredient was above drop target.
    // However, keeps returning false not sure why?.
    public bool IsPointAboveTarget(Vector3 releasePoint){
        Vector2 releasePoint2D = new Vector2(releasePoint.x,releasePoint.y);
        int count = Physics2D.OverlapPoint(releasePoint2D, ContactFilter2D.noFilter, colliders);
        bool isColliding = false;
        for (int i = 0; i < count; i++) {
            isColliding |= colliders[i] == TargetCollider;
        }
        return isColliding;
    }


}
