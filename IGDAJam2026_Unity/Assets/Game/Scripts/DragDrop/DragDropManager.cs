using UnityEngine;
using System.Collections.Generic;

public class DragDropManager : MonoBehaviour
{
    [SerializeField] private List<DropTarget>AllDropTargets =  new List<DropTarget>();
    private List<DraggableIngredient>AllIngredeints = new List<DraggableIngredient>();

    private void Start()
    {
        DraggableIngredient.OnIngredientSpawned += RegisterIngredient;
        
    }

   
    public void RegisterIngredient(DraggableIngredient ingredient){
        AllIngredeints.Add(ingredient);
        ingredient.OnDropped += HandleIngredientDropped ;
    }

    public void RegisterDropTarget(DropTarget target){
        AllDropTargets.Add(target);
    }

    private void HandleIngredientDropped(DraggableIngredient ingredient , Vector3 releasePoint, IngredientData Data){
        DropTarget landedIn = null;
        foreach(DropTarget target in AllDropTargets){
            bool isInside = target.IsPointAboveTarget(releasePoint);
            if(isInside){
                landedIn = target;
                Debug.Log("Landed on a target ");
                break ;
            }
        }

        if(landedIn!=null){
            Debug.Log("Checkinng which target ingredient landed on....") ;

        } else {

        }
    }
}
