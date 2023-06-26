using System;
using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;
using Random = UnityEngine.Random;

public class NetworkSpawnerController : NetworkBehaviour, IPlayerJoined, IPlayerLeft
{
    [SerializeField] private NetworkPrefabRef gameBallNetworkPrefab;
    [SerializeField] private NetworkPrefabRef playerNetworkPrefab;

    [SerializeField, Range(0f, 10f)]
    private float randomSpawnPositionRange = 5f;

    private List<NetworkObject> _spawnedBallObjects = new List<NetworkObject>();
    private Dictionary<PlayerRef, NetworkObject> _cubePlayers = new Dictionary<PlayerRef, NetworkObject>();
    private NetworkObject _ball;
    private Transform _ballVisual;

    public override void Spawned()
    {
        if (Runner.IsServer)
        {
            SpawnGameBall();
        }
    }

    private void SpawnGameBall()
    {
        var pos = new Vector3(0, 2f, 0);
        var _ball = Runner.Spawn(gameBallNetworkPrefab, pos, Quaternion.identity);
        _ballVisual = _ball.transform.GetChild(0).transform;
    }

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
            var ballNetworkObject = Runner.Spawn(gameBallNetworkPrefab, randomPos, Quaternion.identity);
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

    public void PlayerJoined(PlayerRef player)
    {
        if (Runner.IsServer)
        {
            SpawnPlayerObject(player);
        }
    }

    private void SpawnPlayerObject(PlayerRef player)
    {
        var randomPos = new Vector3(Random.Range(-randomSpawnPositionRange, randomSpawnPositionRange), 2f, Random.Range(-randomSpawnPositionRange, randomSpawnPositionRange));
        var cubePlayer = Runner.Spawn(playerNetworkPrefab, randomPos, Quaternion.identity, player);
        _cubePlayers.Add(player, cubePlayer);
        var playerScript = cubePlayer.GetComponent<Player>();
        playerScript.SetGameBall(_ballVisual);
    }

    public void PlayerLeft(PlayerRef player)
    {
        if (Runner.IsServer)
        {
            DeSpawnPlayerObject(player);
        }
    }

    private void DeSpawnPlayerObject(PlayerRef player)
    {
        if (_cubePlayers.TryGetValue(player, out var demoObject))
        {
            Runner.Despawn(demoObject);
            _cubePlayers.Remove(player);
        }
    }
}
