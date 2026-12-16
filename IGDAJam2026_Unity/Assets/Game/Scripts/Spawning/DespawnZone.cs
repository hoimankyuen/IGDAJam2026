using System;
using UnityEngine;

public class DespawnZone : MonoBehaviour
{
    private void OnTriggerEnter2D (Collider2D other)
    {
        if(other.TryGetComponent<DraggableIngredient>(out DraggableIngredient ingredient))
        {
            if(!ingredient.IsBeingDragged)
            {
                ingredient.DespawnIngredient();
            }
        }
        if(other.TryGetComponent<Jam>(out Jam jam))
        {
            jam.DespawnJam();
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.TryGetComponent<DraggableIngredient>(out DraggableIngredient ingredient))
        {
            if(!ingredient.IsBeingDragged)
            {
                ingredient.DespawnIngredient();
            }
        }
    }
}
