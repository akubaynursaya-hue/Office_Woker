using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject objectToSpawn; 
    public float spawnInterval = 2f; 

    private float timer;

    void Update()
    {
        // Increment the timer by the time elapsed since the last frametimer += Time.deltaTime;

        // Check if the timer exceeds the spawn interval
        if (timer >= spawnInterval)
        {
            SpawnObject();
            timer = 0f; // Reset the timer
        }
    }

    void SpawnObject()
    {
        // Instantiate the object at the spawner's position and rotation
        Instantiate(objectToSpawn, transform.position, transform.rotation);
    }
}
