using UnityEngine;
using System.Collections.Generic;
using MoonlightTools.GeneralTools;

public class IngredientManager : MonoBehaviourSingleton<IngredientManager>
{
    [Header("Components")] 
    [SerializeField] private Transform newSpawningPoint;
    [SerializeField] private List<Transform> defaultSpawningPoints = new List<Transform>();
    
    [Header("Settings")]
    [SerializeField] private List<IngredientDataPerDay> ingredientDatasPerDay = new List<IngredientDataPerDay>();
    [SerializeField] private int preventRepeatsCount;
    
    private readonly List<IngredientDropTarget> _ingredientDropTargets =  new List<IngredientDropTarget>();
    private readonly List<DraggableIngredient> _ingredients = new List<DraggableIngredient>();
    private readonly Queue<IngredientData> _ingredientSpawnedQueue = new Queue<IngredientData>();

    private int _currentDay;
    
    // ======== Unity Messages ========

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(newSpawningPoint.position, 0.5f);
        foreach (Transform defaultSpawningPoint in defaultSpawningPoints)
        {
            Gizmos.DrawWireSphere(defaultSpawningPoint.position, 0.5f);
        }
    }
    
    // ======== Registering ========
    
    public void RegisterIngredient(DraggableIngredient ingredient)
    {
        if (_ingredients.Contains(ingredient))
            return;
        
        _ingredients.Add(ingredient);
        ingredient.OnDropped += HandleIngredientDropped ;
    }

    public void DeregisterIngredient(DraggableIngredient ingredient)
    {
        if (!_ingredients.Contains(ingredient))
            return;
        
        _ingredients.Remove(ingredient);
        ingredient.OnDropped -= HandleIngredientDropped ;

    }

    public void RegisterDropTarget(IngredientDropTarget target)
    {
        _ingredientDropTargets.Add(target);
    }
    
    // ======== Resetting ========

    public void ResetIngredientsAsDay(int day)
    {
        _currentDay = day;

        DespawnAllExistingIngredients();
        SpawnInitialIngredients();
    }
    
    // ======== Ingredient Functionalities ========

    private void SpawnInitialIngredients()
    {
        foreach (Transform defaultSpawningPoint in defaultSpawningPoints)
        {
            SpawnIngredient(defaultSpawningPoint);
        }
    }
    
    public void SpawnNewIngredient()
    {
        SpawnIngredient(newSpawningPoint);
    }
    
    private void SpawnIngredient(Transform spawningPoint)
    {
        if (ingredientDatasPerDay[_currentDay].Count() <= 0)
            return;
        
        IngredientData ingredientData = null;
        for (int i = 0; i < 50; i++)
        {
            ingredientData = ingredientDatasPerDay[_currentDay].GetNextIngredientData();
            if (!_ingredientSpawnedQueue.Contains(ingredientData))
            {
                _ingredientSpawnedQueue.Enqueue(ingredientData);
                if (_ingredientSpawnedQueue.Count > preventRepeatsCount)
                {
                    _ingredientSpawnedQueue.Dequeue();
                }
                break;
            }
        }

        if (ingredientData != null)
        {
            Instantiate(ingredientData.Prefab, spawningPoint.position, spawningPoint.rotation, transform);

        }
    }

    private void DespawnAllExistingIngredients()
    {
        List<DraggableIngredient> ingredientsToRemove = new List<DraggableIngredient>(_ingredients);
        foreach (DraggableIngredient ingredient in ingredientsToRemove)
        {
            Destroy(ingredient.gameObject);
        }
        _ingredients.Clear();

        _ingredientSpawnedQueue.Clear();
    }
    
    private void HandleIngredientDropped(DraggableIngredient ingredient , Vector3 releasePoint, IngredientData Data){
        IngredientDropTarget landedIn = null;
        foreach(IngredientDropTarget target in _ingredientDropTargets){
            bool isInside = target.IsPointAboveTarget(releasePoint);
            if(isInside){
                landedIn = target;
                break ;
            }
        }

        if(landedIn!=null){
            
            landedIn.IngredientReceived(ingredient);

        } else {

        }
    }
}
