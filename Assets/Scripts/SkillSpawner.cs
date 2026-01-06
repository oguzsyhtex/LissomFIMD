using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillSpawner : MonoBehaviour
{
    public GameObject[] powerPrefabs;
    public Transform spawnPoint;
    public Transform player;

    public float spawnDelay = 3f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnDelay)
        {
            SpawnPower();
            timer = 0f;
        }
    }

    void SpawnPower()
    {
        GameObject prefab = powerPrefabs[Random.Range(0, powerPrefabs.Length)];

        Vector3 pos = spawnPoint.position + spawnPoint.forward;

        GameObject obj = Instantiate(prefab, pos, Quaternion.identity);

        obj.AddComponent<SkillMove>().target = player;

    }
}
