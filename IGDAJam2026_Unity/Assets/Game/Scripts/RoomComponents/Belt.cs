using System.Collections.Generic;
using UnityEngine;

public class Belt : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private List<BeltSection> beltSections;
    [SerializeField] private BeltButton beltButton;
    
    private bool _isMoving;
    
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
}
