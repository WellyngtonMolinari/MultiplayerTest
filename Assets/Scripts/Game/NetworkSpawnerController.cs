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

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            SpawnBall();
        }
    }

    private void SpawnBall()
    {
        if (Runner.IsServer)
        {
            var randomPos = new Vector3(Random.Range(-randomSpawnPositionRange, randomSpawnPositionRange), 2f, Random.Range(-randomSpawnPositionRange, randomSpawnPositionRange));
            Runner.Spawn(ballNetworkPrefab, randomPos, Quaternion.identity);
        }
    }
}
