using UnityEngine;
using System;
using System.Collections;
using MoonlightTools.AudioSystem;
using Random = UnityEngine.Random;

public class DraggableIngredient : DraggableObject
{
    [SerializeField] private IngredientData ingredientData;
    
    public IngredientData Data => ingredientData;
    
    public event Action<DraggableIngredient,Vector3,IngredientData>  OnDropped;
   
    private bool _despawning;
    
    protected override void Start()
    {
        base.Start();

        IngredientManager.Instance.RegisterIngredient(this);
    }

    protected override void OnStartDrag(Vector3 pressPosition)
    {
        base.OnStartDrag(pressPosition);
        AudioManager.Instance.PlaySoundEffect($"sfx_ing_pickup_0{Random.Range(1, 4)}");
    }
    
    protected override void OnEndDrag(Vector3 releasePosition)
    {
        base.OnEndDrag(releasePosition);
        
        OnDropped?.Invoke(this, releasePosition, ingredientData);
        AudioManager.Instance.PlaySoundEffect($"sfx_ing_drop_0{Random.Range(1, 4)}");
    }

    public void DespawnIngredient()
    {
        if (_despawning)
            return;

        _despawning = true;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.angularVelocity = 0;
        rb.linearVelocity = Vector2.zero;
        thisCollider.enabled = false;
        EnableDrag(false);

        StartCoroutine(DespawnSequence());
    }
    
    private IEnumerator DespawnSequence()
    {
        float startTime = Time.time;
        float duration = 0.7f;
        while (Time.time - startTime < duration)
        {
            transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, (Time.time - startTime)/ duration);
            transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, transform.localEulerAngles.z - 360 * Time.deltaTime);
            yield return null;
        }
        IngredientManager.Instance.DeregisterIngredient(this);
        Destroy(gameObject);
    }
    
    public void Move(Vector3 movement)
    { // used only by conveyor belt
        rb.MovePosition(transform.position + movement);
    }
}
