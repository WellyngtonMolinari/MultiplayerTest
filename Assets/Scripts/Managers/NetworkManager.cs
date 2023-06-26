using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using EditorButton;
using Fusion;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkManager : MonoBehaviour, INetworkRunnerCallbacks
{

    [SerializeField]
    private string roamCode;

    private NetworkRunner _networkRunner;

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        Debug.Log("Player is connected!");
    }
    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        Debug.Log("Player disconected!");
    }
    public void OnInput(NetworkRunner runner, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
    public void OnConnectedToServer(NetworkRunner runner) { }
    public void OnDisconnectedFromServer(NetworkRunner runner) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ArraySegment<byte> data) { }
    public void OnSceneLoadDone(NetworkRunner runner) { }
    public void OnSceneLoadStart(NetworkRunner runner) { }

    public async Task StartGame(GameMode mode, string sessionCode)
    {
        roamCode = sessionCode;
        _networkRunner = gameObject.AddComponent<NetworkRunner>();
        _networkRunner.ProvideInput = true;

        var tryingHost = mode == GameMode.Host;
        Debug.Log(tryingHost 
            ? $"Starting as host with code {roamCode}" 
            : $"Starting as client with code {roamCode}");

        var result = await _networkRunner.StartGame(new StartGameArgs()
        {
            GameMode = mode,
            SessionName = roamCode,
            Scene = SceneManager.GetActiveScene().buildIndex,
            SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>()
        });

        if (result.Ok)
        {
            Debug.Log(tryingHost ? "Game start successfully" : "Game joined successfully");
        }
        else
        {
            Debug.LogError("Game failed to " + (tryingHost ? "join" : "start") + " with result: " + result.ShutdownReason);
        }
    }

    [Button()]
    private void StartAsHost()
    {
        StartGame(GameMode.Host, roamCode);
    }

    [Button()]
    private void StartAsClient()
    {
        StartGame(GameMode.Client, roamCode);
    }
}