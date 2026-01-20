using UnityEngine;

public class SpawnerWin : MonoBehaviour
{
    [Header("Object to Spawn")]
    public GameObject objectToSpawn;

    public float spawnDelay = 30f;

    private bool hasSpawned = false;

    private void Start()
    {
        Invoke(nameof(SpawnObject), spawnDelay);
    }

    private void SpawnObject()
    {
        if (hasSpawned) return;

        hasSpawned = true;

        
        Instantiate(objectToSpawn, transform.position, transform.rotation);
    }
}
