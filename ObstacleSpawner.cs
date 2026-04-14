using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Настройка префабов")]
    public GameObject[] obstaclePrefabs;
    public GameObject starPrefab;

    [Header("Параметры появления")]
    public float spawnInterval = 1.8f;
    public float starChance = 0.3f;
    public float laneDistance = 2.5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObject();
            timer = 0;
        }
    }

    void SpawnObject()
    {
        int lane = Random.Range(0, 3);
        float spawnX = (lane - 1) * laneDistance;
        
        Vector3 spawnPos = new Vector3(spawnX, transform.position.y, 0);

        if (Random.value < starChance)
        {
            Instantiate(starPrefab, spawnPos, Quaternion.identity);
        }
        else
        {
            int randomIndex = Random.Range(0, obstaclePrefabs.Length);
            Instantiate(obstaclePrefabs[randomIndex], spawnPos, Quaternion.identity);
        }
    }
}