using System;
using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;
using Random = UnityEngine.Random;

public class NetworkSpawnerController : NetworkBehaviour
{
    [SerializeField] private NetworkPrefabRef ballNetworkPrefab;

    [SerializeField, Range(0f, 10f)]
    private float randomSpawnPositionRange = 5f;

    private List<NetworkObject> _spawnedBallObjects = new List<NetworkObject>();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            SpawnBall();
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            DesSpawnBalls();
        }
    }

    private void SpawnBall()
    {
        if (Runner.IsServer)
        {
            var randomPos = new Vector3(Random.Range(-randomSpawnPositionRange, randomSpawnPositionRange), 2f, Random.Range(-randomSpawnPositionRange, randomSpawnPositionRange));
            var ballNetworkObject = Runner.Spawn(ballNetworkPrefab, randomPos, Quaternion.identity);
            _spawnedBallObjects.Add(ballNetworkObject);
        }
    }

    private void DesSpawnBalls()
    {
        if (Runner.IsServer)
        {
            foreach (var ball in _spawnedBallObjects)
            {
                Runner.Despawn(ball);
            }
        }
    }
}
