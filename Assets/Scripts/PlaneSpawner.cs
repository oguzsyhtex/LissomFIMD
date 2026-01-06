using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneSpawner : MonoBehaviour
{
    public GameObject planePrefab;
    public float spawnDelay = 1f;
    public float planeLength = 20f;
    public float destroyDelay = 1f;

    private Vector3 NextSpawnPosition;

     void Start()
    {
        NextSpawnPosition = transform.position;
        InvokeRepeating("SpawnPlane", 0f, spawnDelay);
    }

    void SpawnPlane()
    {
       GameObject Road= Instantiate(planePrefab, NextSpawnPosition, Quaternion.identity);
        NextSpawnPosition.z += planeLength;

        Destroy(Road, destroyDelay);
    }

}
