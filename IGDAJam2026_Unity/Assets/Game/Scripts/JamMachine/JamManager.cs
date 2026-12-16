using MoonlightTools.GeneralTools;
using UnityEngine;

public class JamManager : MonoBehaviourSingleton<JamManager>
{
    [Header("Components")]
    [SerializeField] private GameObject jamPrefab;
    [SerializeField] private Transform jamContainer;
    
    ManagedObjectPool<JamManager, Jam> _jamPool;
    
    // ======== Unity Messages ========

    protected override void Awake()
    {
        base.Awake();
        
        _jamPool = new ManagedObjectPool<JamManager, Jam>(this, jamContainer, jamPrefab);
    }
    
    // ======== Resetting ========

    public void ResetJams()
    {
        _jamPool.DespawnAll();
    }
    
    // ======== Functionalities ========

    public void SpawnJam(Vector3 position, bool isHot, bool isCompleted, bool isOverBlended, bool isUnderBlended, bool isBurnt, bool causeSickness, IngredientColour colour)
    {
        Jam jam = _jamPool.Spawn(position);
        Vector3 localPosition = jam.transform.localPosition;
        localPosition.z = 0;
        localPosition.x += Random.Range(-0.005f, 0.005f);
        jam.transform.localPosition = localPosition;
        jam.Setup(isHot, isCompleted, isOverBlended, isUnderBlended, isBurnt, causeSickness, colour);
    }

    public void DespawnJam(Jam jam)
    {
        _jamPool.Despawn(jam);
    }
}
