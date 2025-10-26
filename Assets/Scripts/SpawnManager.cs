using UnityEngine;
using System.Collections.Generic; // Needed for using Lists

public class SpawnManager : MonoBehaviour
{

    public GameObject avoidPrefab;
    [Tooltip("The 'Gather' item prefab.")]
    public GameObject gatherPrefab;


    public Transform centerPoint;

    public List<Transform> spawnPoints;


    public float spawnRate = 1f;
    private float nextSpawnTime = 0f;


    private List<GameObject> prefabsToSpawn;

    void Start()
    {

        if (avoidPrefab == null || gatherPrefab == null)
        {   
            this.enabled = false;
            return;
        }

        if (centerPoint == null)
        {
            this.enabled = false;
            return;
        }

        if (spawnPoints.Count == 0)
        {   
            this.enabled = false;
            return;
        }

        prefabsToSpawn = new List<GameObject>();
        prefabsToSpawn.Add(avoidPrefab);
        prefabsToSpawn.Add(gatherPrefab);
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            int spawnPointIndex = Random.Range(0, spawnPoints.Count);
            Transform randomSpawnPoint = spawnPoints[spawnPointIndex];

 
            int prefabIndex = Random.Range(0, prefabsToSpawn.Count); 
            GameObject prefabToSpawn = prefabsToSpawn[prefabIndex];

            GameObject enemyObj = Instantiate(prefabToSpawn, randomSpawnPoint.position, randomSpawnPoint.rotation);

            Enemy enemyScript = enemyObj.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.SetTarget(centerPoint);
            }
            else
            {
                Debug.LogWarning("Spawned object " + enemyObj.name + " is missing an 'Enemy.cs' script!");
            }
            nextSpawnTime = Time.time + spawnRate;
        }
    }
}