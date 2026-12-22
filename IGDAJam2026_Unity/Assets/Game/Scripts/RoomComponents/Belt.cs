using System;
using System.Collections.Generic;
using MoonlightTools.AudioSystem;
using UnityEngine;

public class Belt : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private List<BeltSection> beltSections;
    [SerializeField] private BeltButton beltButton;
    
    [Header("Components")] 
    [SerializeField] private float slowMovingSpeed;
    [SerializeField] private float fastMovingSpeed;
    [SerializeField] private float spawningDistance;
    
    private bool _isFast;
    private float _remainingDistanceToSpawn;
    
    private readonly HashSet<DraggableIngredient> _collidingIngredients = new HashSet<DraggableIngredient>();
    private readonly HashSet<Jam> _collidingJams = new HashSet<Jam>();
    
    private LoopingSoundPlayer _loopingSoundPlayer;
    
    // ======== Unity Message ========

    private void Awake()
    {
        if (beltButton != null)
        {
            beltButton.Pressed += OnButtonPressed;
            beltButton.Released += OnButtonReleased;
        }
    }

    private void Start()
    {
        _loopingSoundPlayer = AudioManager.Instance.GetLoopingSoundEffectPlayer(gameObject, "sfx_belt_motor_loop");
        
        _isFast = false;
        StartSectionsMoving(false);
    }

    private void OnDestroy()
    {
        if (beltButton != null)
        {
            beltButton.Pressed -= OnButtonPressed;
            beltButton.Released -= OnButtonReleased;
        }
    }

    private void FixedUpdate()
    {
        SpawnIngredientPerDistance();
        MoveAllCollidingObjects(_isFast);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DraggableIngredient ingredient = other.GetComponentInParent<DraggableIngredient>();
        if(ingredient != null)
        {
            _collidingIngredients.Add(ingredient);
        }
        
        Jam jam = other.GetComponentInParent<Jam>();
        if(jam != null)
        {
            _collidingJams.Add(jam);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        DraggableIngredient ingredient = other.GetComponentInParent<DraggableIngredient>();
        if(ingredient != null)
        {
            _collidingIngredients.Remove(ingredient);
        }
        
        Jam jam = other.GetComponentInParent<Jam>();
        if(jam != null)
        {
            _collidingJams.Remove(jam);
        }
    }

    // ======== Button Messages ========

    private void OnButtonPressed()
    {
        _isFast = true;
        StartSectionsMoving(_isFast);
    }

    private void OnButtonReleased()
    {
        _isFast = false;
        StartSectionsMoving(_isFast);
    }
    
    // ======= Functionalities =======

    private void SpawnIngredientPerDistance()
    {
        if (_remainingDistanceToSpawn <= 0)
        {
            _remainingDistanceToSpawn = spawningDistance;
            IngredientManager.Instance.SpawnNewIngredient();
        }
    }
    
    private void StartSectionsMoving(bool isFast)
    {
        if (isFast)
        {
            _loopingSoundPlayer.Play();
        }
        else
        {
            _loopingSoundPlayer.Stop();
        }
        
        foreach (BeltSection beltSection in beltSections)
        {
            beltSection.SetMovingSpeed(isFast ? fastMovingSpeed : slowMovingSpeed);
        }
    }

    private void MoveAllCollidingObjects(bool isFast)
    {
        float movement = (isFast ? fastMovingSpeed : slowMovingSpeed) * Time.fixedDeltaTime;
        _remainingDistanceToSpawn -= movement;
        foreach (DraggableIngredient ingredient in _collidingIngredients)
        {
            if (ingredient.IsBeingDragged)
                continue;
            
            ingredient.Move(Vector3.right * movement);
        }
        foreach (Jam jam in _collidingJams)
        {
            jam.Move(Vector3.right * movement);
        }
    }
}
