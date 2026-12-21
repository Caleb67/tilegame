
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Assertions;

public class ServerPlayersManager : MonoBehaviour {
    [SerializeField] uint initialInventoryCapacity;
    [SerializeField] NetworkObject playerPrefab;

    static ServerPlayersManager _s_instance;
    public static ServerPlayersManager s_instance {
        get {
            if (_s_instance == null) {
                _s_instance = FindAnyObjectByType<ServerPlayersManager>();
            }
            return _s_instance;
        }
    }

    void Start() {
        this.availablePlayers = LevelData
            .LoadInfoFromFileSync(
                PlayerData.s_instance.saveName
            )
            .players;

        NetworkManager.Singleton.OnClientDisconnectCallback += DisconnectPlayer;
    }

    [NonSerialized] public Dictionary<ulong, PlayerInfo> players = new();

    public List<PlayerInfo> availablePlayers = new();

    public bool TryCreateNewPlayer(ulong clientId, String name) {
        Assert.IsTrue(GameData.isServer);

        foreach (var player in this.availablePlayers) {
            if (player.playerName == name) {
                Debug.LogWarning("client attempted to make an already existing player!");
                return false;
            }
        }

        var newInventory = new Inventory {
            capacityUnits = this.initialInventoryCapacity
        };

        this.players.Add(clientId, new PlayerInfo {
            inventory = newInventory,
            playerName = name,
            playerPositon = new(4f, 4f)
        });

        InstantiatePlayer(clientId, this.players[clientId]);

        return true;
    }

    public bool TryLoadPlayer(ulong clientId, String name) {
        var playerInfo = this.availablePlayers
            .FirstOrDefault(
                it => it.playerName == name
            );

        if (playerInfo is null) return false;
        else {
            this.availablePlayers.Remove(playerInfo);
            this.players[clientId] = playerInfo;
            InstantiatePlayer(clientId, playerInfo);
            return true;
        }
    }

    void InstantiatePlayer(ulong clientId, PlayerInfo player) {
        var pos = player.playerPositon;

        var playerObject = Instantiate(this.playerPrefab, pos, Quaternion.identity);
        playerObject.SpawnWithOwnership(clientId);
    }

    public List<PlayerInfo> GetPlayersToSave() {
        return this.players.Values
            .Concat(this.availablePlayers)
            .ToList();
    }

    [Rpc(SendTo.Everyone)]
    public void CleanupPlayerRpc(NetworkObject me) {
        if (GameData.isServer) {
            SavePlayerData(me);
        }
        me.GetComponentInChildren<SwimInWater>()
            .OnDestroy();
    }

    void SavePlayerData(NetworkObject player) {
        var position = player.transform.position;
        this.players[player.OwnerClientId].playerPositon = position;
    }

    public void DisconnectPlayer(ulong clientId) {
        this.players.Remove(
            clientId,
            out var playerInfo
        );
        if (playerInfo == null) return;
        else {
            this.availablePlayers.Add(playerInfo);
        }
    }
}