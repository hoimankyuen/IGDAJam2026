using System;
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
    [SerializeField] private Sprite normalJamSprite;
    [SerializeField] private Sprite overBlendedJamSprite;
    [SerializeField] private Sprite underBlendedJamSprite;
    [SerializeField] private JamColours jamColours;
    [SerializeField] private float normalJamColliderSize;
    [SerializeField] private float smallJamColliderSize;
    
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

        spriteRenderer.sprite = IsOverBlended ? overBlendedJamSprite : IsUnderBlended ? underBlendedJamSprite : normalJamSprite;
        spriteRenderer.color = IsBurnt ? jamColours.Burnt : Colour switch
            {
                IngredientColour.Red => jamColours.Red,
                IngredientColour.Blue => jamColours.Blue,
                IngredientColour.Yellow => jamColours.Yellow,
                IngredientColour.Other => jamColours.Mixed,
                IngredientColour.None => jamColours.None,
                _ => jamColours.None
            };
        collider.radius = IsOverBlended ? smallJamColliderSize : normalJamColliderSize;
        //Debug.Log($"IsHot: {IsHot}, IsCompleted: {IsCompleted}, IsOverBlended: {IsOverBlended}, IsUnderBlended: {IsUnderBlended}, IsBurnt: {IsBurnt}, Colour: {Colour}");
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
