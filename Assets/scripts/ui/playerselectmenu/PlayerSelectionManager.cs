
using System;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;

public class PlayerSelectionManager : NetworkBehaviour {
    public String[] entries;

    public void OnChooseEntry(String name) {
        ChoosePlayerRpc(this.OwnerClientId, name);
    }
    public void MakeNewPlayer(String name) {
        MakeNewPlayerRpc(this.OwnerClientId, name);
    }

    public override void OnNetworkSpawn() {
        if (this.IsOwner) OnClientsideNetworkSpawn();
        base.OnNetworkSpawn();
    }
    void OnClientsideNetworkSpawn() {
        GameData.s_playerSelectionManager = this;
        RequestPlayerEntriesRpc();
    }

    [Rpc(SendTo.Authority)]
    void RequestPlayerEntriesRpc() {
        var entries = ServerPlayersManager.s_instance.availablePlayers
            .Select(player => player.playerName)
            .Select(playerName => new FixedString32Bytes(playerName));
        FillEntriesRpc(entries.ToArray());
    }
    [Rpc(SendTo.Owner)]
    void FillEntriesRpc(FixedString32Bytes[] entries) {
        this.entries = entries.Select(entry => entry.ToString()).ToArray();

        FindAnyObjectByType<UIManager>().SetActiveUI(
            UIManager.UIType.PlayerSelection
        );
    }

    [Rpc(SendTo.Authority)]
    void MakeNewPlayerRpc(ulong clientId, String name) {
        var playersManager = ServerPlayersManager.s_instance;
        var success = playersManager.TryCreateNewPlayer(clientId, name);

        if (!success) return;
        else {
            var ownersPlayer = playersManager.players[clientId];
            UnloadPlayerSelectionRpc(ownersPlayer);
        }
    }
    [Rpc(SendTo.Authority)]
    void ChoosePlayerRpc(ulong clientId, String name) {
        var playersManager = ServerPlayersManager.s_instance;
        var success = playersManager.TryLoadPlayer(clientId, name);

        if (!success) return;
        else {
            var ownersPlayer = playersManager.players[clientId];
            UnloadPlayerSelectionRpc(ownersPlayer);
        }
    }

    [Rpc(SendTo.Owner)]
    void UnloadPlayerSelectionRpc(PlayerInfo playerInfo) {
        FindAnyObjectByType<UIManager>().SetActiveUI(
            UIManager.UIType.None
        );
    }
}