using System.Collections;
using MoonlightTools.GeneralTools;
using UnityEngine;

public class Jam : ManagedPooledObject<JamManager>
{
    [Header("Components")]
    [SerializeField] private Rigidbody2D rigidBody;
    [SerializeField] private CircleCollider2D collider;

    [Header("Settings")]
    [SerializeField] private float initialScale;
    
    public bool IsHot { get; private set; }
    public bool IsCompleted { get; private set; }
    public IngredientColour Colour { get; private set; }
    
    private bool _despawning;
    
    // ======== Spawning & Despawning ========
    
    public void Setup()
    {
        _despawning = false;
        rigidBody.bodyType = RigidbodyType2D.Dynamic;
        collider.enabled = true;
        transform.localScale = Vector3.one * initialScale;
    }
    
    public void DespawnJam()
    {
        if (_despawning)
            return;

        _despawning = true;
        rigidBody.bodyType = RigidbodyType2D.Kinematic;
        rigidBody.angularVelocity = 0;
        rigidBody.linearVelocity = Vector2.zero;
        collider.enabled = false;
        StartCoroutine(DespawnSequence());
    }

    private IEnumerator DespawnSequence()
    {
        float startTime = Time.time;
        float duration = 0.7f;
        while (Time.time - startTime < duration)
        {
            transform.localScale = Vector3.Lerp(Vector3.one * initialScale, Vector3.zero, (Time.time - startTime)/ duration);
            transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, transform.localEulerAngles.z + 360 * Time.deltaTime);
            yield return null;
        }

        _manager.DespawnJam(this);
    }
    
    // ======== Movement ========
    
    public void Move(Vector3 movement)  // used only by conveyor belt
    {
        rigidBody.MovePosition(transform.position + movement);
    }
}
