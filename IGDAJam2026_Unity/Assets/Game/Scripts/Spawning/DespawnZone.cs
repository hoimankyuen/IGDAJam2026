using UnityEngine;

public class DespawnZone : MonoBehaviour
{
    private void OnTriggerEnter2D (Collider2D ingredientCollider)
    {
        if(ingredientCollider.TryGetComponent<DraggableIngredient>(out DraggableIngredient ingredient))
        {
            if(!ingredient.IsBeingDragged)
            {
                ingredient.DespawnIngredient();
            }
        }
        if(ingredientCollider.TryGetComponent<Jam>(out Jam jam))
        {
            jam.DespawnJam();
        }
    }
}
