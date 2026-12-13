using UnityEngine;
using System;

public class DraggableIngredient : DraggableObject
{
    [SerializeField] private IngredientData  IngredientData ;
    
    public event Action<DraggableIngredient,Vector3,IngredientData>  OnDropped;
    public static event Action<DraggableIngredient> OnIngredientSpawned;
   
    protected override void Start()
    {
        base.Start();
        OnIngredientSpawned?.Invoke(this);
    }


    protected override void OnEndDrag(Vector3 releasePosition)
    {
        base.OnEndDrag(releasePosition);
        
        OnDropped?.Invoke(this, releasePosition, IngredientData);
    }

    public void Move(Vector3 movement) { // used only by conveyor belt
        rb.MovePosition(transform.position + movement);
    }
}
