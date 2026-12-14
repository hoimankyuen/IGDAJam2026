using UnityEngine;
using System.Collections.Generic;
using MoonlightTools.GeneralTools;

public class IngredientManager : MonoBehaviourSingleton<IngredientManager>
{
    private readonly List<IngredientDropTarget> _ingredientDropTargets =  new List<IngredientDropTarget>();
    private readonly List<DraggableIngredient> _ingredients = new List<DraggableIngredient>();

    protected override void Awake()
    {
        base.Awake();
        
        DraggableIngredient.OnIngredientSpawned += RegisterIngredient;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        DraggableIngredient.OnIngredientSpawned -= RegisterIngredient;
    }
   
    public void RegisterIngredient(DraggableIngredient ingredient){
        _ingredients.Add(ingredient);
        ingredient.OnDropped += HandleIngredientDropped ;
    }

    public void RegisterDropTarget(IngredientDropTarget target){
        _ingredientDropTargets.Add(target);
    }

    private void HandleIngredientDropped(DraggableIngredient ingredient , Vector3 releasePoint, IngredientData Data){
        IngredientDropTarget landedIn = null;
        foreach(IngredientDropTarget target in _ingredientDropTargets){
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
