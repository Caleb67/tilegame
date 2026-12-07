
using Unity.Cinemachine;
using Unity.Netcode;

public class PlayerCamera : NetworkBehaviour {
    public override void OnNetworkSpawn() {
        if (!this.IsOwner) return;
        else OwnCamera();
    }

    void OwnCamera() {
        var camera = FindAnyObjectByType<CinemachineCamera>();
        //camera.LookAt = this.transform;
        camera.Follow = this.transform;
    }
}