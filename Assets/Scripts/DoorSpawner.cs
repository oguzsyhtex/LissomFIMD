using UnityEngine;

public class DoorSpawner : MonoBehaviour
{
    public GameObject doorPrefab;
    public float spawnDelay = 3f;
    public Transform spawnPoint;

    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnDelay)
        {
            SpawnDoor();
            timer = 0;
        }
    }

    void SpawnDoor()
    {

        float[] possibleRotations = { 0f, 90f, };
        int randomIndex = Random.Range(0, possibleRotations.Length);
        float randomX = possibleRotations[randomIndex];

        Quaternion spawnRotation = Quaternion.Euler(randomX, 0f, 0f);

        Instantiate(doorPrefab, spawnPoint.position, spawnRotation);
    }
}


