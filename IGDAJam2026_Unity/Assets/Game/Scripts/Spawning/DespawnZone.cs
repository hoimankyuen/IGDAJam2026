using System;
using MoonlightTools.AudioSystem;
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
                AudioManager.Instance.PlaySoundEffect("sfx_ing_into_bin");
            }
        }
        if(other.TryGetComponent<Jam>(out Jam jam))
        {
            jam.DespawnJam();
            AudioManager.Instance.PlaySoundEffect("sfx_jam_splat_hand");
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(other.TryGetComponent<DraggableIngredient>(out DraggableIngredient ingredient))
        {
            if(!ingredient.IsBeingDragged)
            {
                ingredient.DespawnIngredient();
                AudioManager.Instance.PlaySoundEffect("sfx_ing_into_bin");
            }
        }
    }
}
