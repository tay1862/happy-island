using UnityEngine;
using Mirror;
using HappyIsland.Core;

namespace HappyIsland.Networking
{
    public class HappyNetworkManager : NetworkManager
    {
        public static HappyNetworkManager Instance => singleton as HappyNetworkManager;

        [Header("Happy Island Settings")]
        public int maxPlayers = 10;
        public string roomName = "Happy Island Room";
        public Difficulty defaultDifficulty = Difficulty.Normal;

        [Header("Prefabs")]
        public GameObject playerPrefab;

        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            // Spawn player at random spawn point
            Transform startPos = GetStartPosition();
            GameObject player = startPos != null
                ? Instantiate(playerPrefab, startPos.position, startPos.rotation)
                : Instantiate(playerPrefab);

            NetworkServer.AddPlayerForConnection(conn, player);

            // Notify all players
            string playerName = $"Player {conn.connectionId}";
            RpcPlayerJoined(playerName);
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            string playerName = $"Player {conn.connectionId}";
            RpcPlayerLeft(playerName);
            base.OnServerDisconnect(conn);
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            Debug.Log("Server started!");
        }

        public override void OnStopServer()
        {
            base.OnStopServer();
            Debug.Log("Server stopped!");
        }

        [ClientRpc]
        void RpcPlayerJoined(string playerName)
        {
            string message = LocalizationManager.Instance?.GetText("player_joined", playerName) 
                ?? $"{playerName} joined";
            Debug.Log(message);
            // TODO: Show in UI
        }

        [ClientRpc]
        void RpcPlayerLeft(string playerName)
        {
            string message = LocalizationManager.Instance?.GetText("player_left", playerName) 
                ?? $"{playerName} left";
            Debug.Log(message);
            // TODO: Show in UI
        }
    }
}
