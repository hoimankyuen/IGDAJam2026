using System.Collections;
using MoonlightTools.GeneralTools;
using UnityEngine;

public class Jam : ManagedPooledObject<JamManager>
{
    [Header("Components")]
    [SerializeField] private Rigidbody2D rigidBody;
    [SerializeField] private CircleCollider2D collider;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Settings")]
    [SerializeField] private float initialScale;
    [SerializeField] private Color redColour;
    [SerializeField] private Color blueColour;
    [SerializeField] private Color yellowColour;
    [SerializeField] private Color mixedColour;
    [SerializeField] private Color burntColour;
    
    public bool IsHot { get; private set; }
    public bool IsCompleted { get; private set; }
    public bool IsOverBlended { get; private set; }
    public bool IsUnderBlended { get; private set; }
    public bool IsBurnt { get; private set; }
    public bool CauseSickness { get; private set; }
    public IngredientColour Colour { get; private set; }
    
    private bool _despawning;
    
    // ======== Spawning & Despawning ========
    
    public void Setup(bool isHot, bool isCompleted, bool isOverBlended, bool isUnderBlended, bool isBurnt, bool causeSickness, IngredientColour colour)
    {
        _despawning = false;
        rigidBody.bodyType = RigidbodyType2D.Dynamic;
        collider.enabled = true;
        transform.localScale = Vector3.one * initialScale;
        
        IsHot = isHot;
        IsCompleted = isCompleted;
        IsOverBlended = isOverBlended;
        IsUnderBlended = isUnderBlended;
        IsBurnt = isBurnt;
        CauseSickness = causeSickness;
        Colour = colour;

        spriteRenderer.color = IsBurnt ? burntColour : Colour switch
            {
                IngredientColour.Red => redColour,
                IngredientColour.Blue => blueColour,
                IngredientColour.Yellow => yellowColour,
                IngredientColour.Other => mixedColour,
                _ => mixedColour
            };
        
        Debug.Log($"IsHot: {IsHot}, IsCompleted: {IsCompleted}, IsOverBlended: {IsOverBlended}, IsUnderBlended: {IsUnderBlended}, IsBurnt: {IsBurnt}, Colour: {Colour}");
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
