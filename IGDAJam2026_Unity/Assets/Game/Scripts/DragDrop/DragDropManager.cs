using UnityEngine;
using System.Collections.Generic;

public class DragDropManager : MonoBehaviour
{
    public List<DropTarget>AllDropTargets =  new List<DropTarget>();

    void Start()
    {
        DraggableIngredient[] AllIngredeints = FindObjectsOfType<DraggableIngredient>();
        foreach(DraggableIngredient ingredient in AllIngredeints){
            ingredient.OnDropped += HandleIngredientDropped;
        }
    }

    void Update()
    {  
    }

    void HandleIngredientDropped(DraggableIngredient ingredient , Vector3 releasePoint, IngredientData Data){
        DropTarget landedIn = null;
        foreach(DropTarget target in AllDropTargets){
            bool isInside = target.IsPointAboveTarget(releasePoint);
            if(isInside){
                landedIn = target;
                break ;
            }
        }

        if(landedIn!=null){

        } else {

        }
    }
}
