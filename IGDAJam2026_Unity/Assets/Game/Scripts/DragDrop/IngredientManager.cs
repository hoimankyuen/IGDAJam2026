using UnityEngine;
using System.Collections.Generic;
using MoonlightTools.GeneralTools;

public class IngredientManager : MonoBehaviourSingleton<IngredientManager>
{
    [SerializeField] private List<IngredientDropTarget> AllIngredientDropTargets =  new List<IngredientDropTarget>();
    private List<DraggableIngredient> AllIngredients = new List<DraggableIngredient>();

    private void Start()
    {
        DraggableIngredient.OnIngredientSpawned += RegisterIngredient;
    }
   
    public void RegisterIngredient(DraggableIngredient ingredient){
        AllIngredients.Add(ingredient);
        ingredient.OnDropped += HandleIngredientDropped ;
    }

    public void RegisterDropTarget(IngredientDropTarget target){
        AllIngredientDropTargets.Add(target);
    }

    private void HandleIngredientDropped(DraggableIngredient ingredient , Vector3 releasePoint, IngredientData Data){
        IngredientDropTarget landedIn = null;
        foreach(IngredientDropTarget target in AllIngredientDropTargets){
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
