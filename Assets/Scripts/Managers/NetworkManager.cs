using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EditorButton;
using Extensions;
using Fusion;
using Fusion.Sockets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkManager : MonoBehaviour, INetworkRunnerCallbacks
{

    [SerializeField]
    private string roamCode;

    [SerializeField] private NetworkRunner networkRunnerPrefab;

    private NetworkRunner _networkRunner;
    private CancellationTokenSource _cancellationTokenSource;
    private readonly int _gameSceneIndex = 1;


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

    public async Task StartGame(GameMode mode, string sessionCode, CancellationToken cancellationToken)
    {

        try
        {
            roamCode = sessionCode;
            if (_networkRunner == null)
            {
                _networkRunner = Instantiate(networkRunnerPrefab, transform);
                _networkRunner.AddCallbacks(this);
                _networkRunner.ProvideInput = true;
            }

            var tryingHost = mode == GameMode.Host;
            Debug.Log(tryingHost
                ? $"Starting as host with code {roamCode}"
                : $"Starting as client with code {roamCode}");

            var result = await _networkRunner.StartGame(new StartGameArgs()
            {
                GameMode = mode,
                SessionName = roamCode,
                Scene = _gameSceneIndex,
                SceneManager = _networkRunner.GetComponent<NetworkSceneManagerDefault>()
            }).WithCancellation(cancellationToken);

            if (result.Ok)
            {
                Debug.Log(tryingHost ? "Game start successfully" : "Game joined successfully");
            }
            else
            {
                Debug.LogError("Game failed to " + (tryingHost ? "join" : "start") + " with result: " + result.ShutdownReason);
            }
        }
        catch (OperationCanceledException)
        {
            Debug.LogError("StartGame Operation was canceled.");
            OnStartCanceled();
        }
        catch (Exception ex)
        {
            Debug.LogError("An error occorred during StartGame: " + ex.Message);
        }
    }

    private void OnStartCanceled()
    {
        if (_networkRunner)
        {
            _networkRunner.Shutdown();
            _networkRunner = null;
        }
    }

}