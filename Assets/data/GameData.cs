
using System;
using Unity.Netcode;
using static UnityEngine.Object;

public class GameData {
    static object _s_isServer;
    public static bool isServer {
        get {
            if (_s_isServer == null) {
                _s_isServer = NetworkManager.Singleton.IsServer;
            }
            return (bool)_s_isServer;
        }
    }

    static object _s_isClientOrHost;
    public static bool isClientOrHost {
        get {
            if (_s_isClientOrHost == null) {
                _s_isClientOrHost = NetworkManager.Singleton.IsClient;
            }
            return (bool)_s_isClientOrHost;
        }
    }

    public static PlaceTile s_myCursor;

    static AllClientBoundRPCs _s_allClientBoundRPCs;
    public static AllClientBoundRPCs s_allClientBoundRPCs {
        get {
            if (_s_allClientBoundRPCs == null) {
                _s_allClientBoundRPCs = FindAnyObjectByType<AllClientBoundRPCs>();
            }
            return _s_allClientBoundRPCs;
        }
    }

    public static ServerboundRPCs s_serverboundRPCs;
    public static PlayerSelectionManager s_playerSelectionManager;

    public static GameType s_gameType = GameType.SINGLEPLAYER;
    public static String s_toConnectAddress = "";
    public static ushort s_port;
}

[Serializable]
public enum GameType {
    SINGLEPLAYER = 0,
    HOST = 1,
    CLIENT = 2
}