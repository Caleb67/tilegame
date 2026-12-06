
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class WorldInit : MonoBehaviour {
    [SerializeField] UIManager uiManager;
    public const ushort PORT = 12345;
    void Start() {
        var success = GameData.s_gameType switch {
            GameType.SINGLEPLAYER => StartSingleplayer(),
            GameType.HOST => StartHost(),
            GameType.CLIENT => StartClient(),
            _ => throw new System.NotImplementedException()
        };

        _ = GameData.isClientOrHost;
        _ = GameData.isServer;
    }

    bool StartSingleplayer() {
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetConnectionData(
            "127.0.0.1",  // to connect address
            PORT, // port
            "127.0.0.1" // to listen address
        );
        return NetworkManager.Singleton.StartHost();
    }
    bool StartHost() {
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetConnectionData(
            "127.0.0.1",  // to connect address
            GameData.s_port, // port
            "0.0.0.0" // to listen address
        );
        return NetworkManager.Singleton.StartHost();
    }
    bool StartClient() {
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetConnectionData(
            GameData.s_toConnectAddress,  // to connect address
            GameData.s_port, // port
            "127.0.0.1" // to listen address
        );
        return NetworkManager.Singleton.StartClient();
    }

    void OnApplicationQuit() {
        //NetworkManager.Singleton.Shutdown();
    }
}