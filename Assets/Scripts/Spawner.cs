
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameConfig config;

    [Header("Препятствия")]
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private float[] obstacleSpawnY;

    [Header("Параметры спавна")]
    [SerializeField] private float spawnX = 12f;
    [SerializeField] private float minDistance = 7f;
    [SerializeField] private float maxDistance = 12f;

    [Header("Монетки")]
    [SerializeField] private float groundY = -3f;

    private float distanceTravelled;
    private float nextSpawnDistance;

    private void Start()
    {
        SetNextSpawnDistance();
    }

    private void Update()
    {
        if (!GameManager.Instance.IsRunning) return;

        distanceTravelled +=
            GameManager.Instance.WorldSpeed * Time.deltaTime;

        if (distanceTravelled >= nextSpawnDistance)
        {
            Spawn();
            distanceTravelled = 0f;
            SetNextSpawnDistance();
        }
    }

    private void SetNextSpawnDistance()
    {
        nextSpawnDistance = Random.Range(minDistance, maxDistance);
    }

    private void Spawn()
    {
        int index = Random.Range(0, obstaclePrefabs.Length);

        GameObject obstacle = Instantiate(
            obstaclePrefabs[index],
            new Vector3(spawnX, obstacleSpawnY[index], 0f),
            Quaternion.identity
        );

        if (Random.value < config.coinSpawnChance)
        {
            GameObject coin = ObjectPool.Instance.GetCoin();

            coin.transform.position = new Vector3(
                spawnX,
                groundY + 2.5f,
                0f
            );
        }
    }
}
