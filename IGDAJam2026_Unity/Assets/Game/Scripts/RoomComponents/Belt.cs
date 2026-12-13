using System;
using System.Collections.Generic;
using UnityEngine;

public class Belt : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private List<BeltSection> beltSections;
    [SerializeField] private BeltButton beltButton;

    [Header("Components")]
    [SerializeField] private float objectMovingSpeed;
    
    private bool _isMoving;
    
    private readonly HashSet<DraggableIngredient> _collidingIngredients = new HashSet<DraggableIngredient>();
    private readonly HashSet<Jam> _collidingJams = new HashSet<Jam>();
    
    // ======== Unity Message ========

    private void Awake()
    {
        _isMoving = false;
        StartSectionsMoving(false);

        if (beltButton != null)
        {
            beltButton.Pressed += OnButtonPressed;
            beltButton.Released += OnButtonReleased;
        }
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
        MoveAllCollidingObjects();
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
        _isMoving = true;
        StartSectionsMoving(_isMoving);
    }

    private void OnButtonReleased()
    {
        _isMoving = false;
        StartSectionsMoving(_isMoving);
    }
    
    // ======= Functionalities =======

    private void StartSectionsMoving(bool moving)
    {
        foreach (BeltSection beltSection in beltSections)
        {
            beltSection.StartMoving(moving);
        }
    }

    private void MoveAllCollidingObjects()
    {
        if (!_isMoving)
            return;

        Vector3 movement = Vector3.right * (objectMovingSpeed * Time.fixedDeltaTime);
        foreach (DraggableIngredient ingredient in _collidingIngredients)
        {
            ingredient.Move(movement);
        }
        foreach (Jam jam in _collidingJams)
        {
            jam.Move(movement);
        }
    }
}
