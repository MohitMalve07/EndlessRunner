using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] obstaclePrefabs;
    public float spawnTime = 3.4f;
    private float timer = 0f;
    [SerializeField] private float speed = 4f;
    private List<GameObject> spawnedObstacles = new List<GameObject>();

    private float timeAlive;
    private float _speed;
    private float _spawntime;

    [Range(0, 1)] public float speedFactor = 0.1f;
    [Range(0, 1)] public float spawnFactor = 0.2f;

    private void Start()
    {
        ResetFactors();
    }

    private void Update()
    {
        spawner();
        CheckAndDestroyObstacles();
    }

    private void spawner()
    {
        timer += Time.deltaTime;
        if (timer > _spawntime)
        {
            spawn();
            timer = 0f;
        }
    }

    private void spawn()
    {
        GameObject obstacleToSpawn = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        GameObject obstacle = Instantiate(obstacleToSpawn, transform.position, Quaternion.identity);
        spawnedObstacles.Add(obstacle);

        Rigidbody2D obstacleRb = obstacle.GetComponent<Rigidbody2D>();
        obstacleRb.velocity = Vector2.left * _speed;
    }

    private void CheckAndDestroyObstacles()
    {
        for (int i = spawnedObstacles.Count - 1; i >= 0; i--)
        {
            if (spawnedObstacles[i].transform.position.x < -12f)
            {
                Destroy(spawnedObstacles[i]);
                spawnedObstacles.RemoveAt(i);
            }
        }
    }

    private void ResetFactors()
    {
        timeAlive = 1f;
        _speed = speed;
        _spawntime = spawnTime;
    }

    private void IncreaseFactor()
    {
        timeAlive += Time.deltaTime;
        _speed = speed * Mathf.Pow(timeAlive, speedFactor);
        _spawntime = spawnTime / Mathf.Pow(timeAlive, spawnFactor);
    }
}
