using UnityEngine;

public class IngredientSpawner : MonoBehaviour
{
    [SerializeField] private GameObject IngredientPrefab;
    [SerializeField] private Transform SpawnPoint;
    [SerializeField] private float spawnInterval = 3f;

    private float timer ; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime ; 
        if( timer >= spawnInterval ){
            SpawnIngredient();
            timer = 0f ;
        }
        
    }

    private void SpawnIngredient(){
        if ( IngredientPrefab != null && SpawnPoint != null ){
            GameObject newIngredient = Instantiate ( IngredientPrefab , SpawnPoint.position ,SpawnPoint.rotation);
        }
    }
}
