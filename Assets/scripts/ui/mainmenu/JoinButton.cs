
using System.Net;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JoinButton : MonoBehaviour {
    [SerializeField] TMP_InputField addressField;
    [SerializeField] TMP_InputField portField;
    public void OnClick() {
        var success = ushort.TryParse(
            this.portField.text,
            out ushort port
        );
        if (!success) return;
        else GameData.s_port = port;
        success = IPAddress.TryParse(
            this.addressField.text,
            out var address
        );
        if (!success) return;
        else GameData.s_toConnectAddress = address.ToString();

        SceneManager.LoadScene(SaveSelection.WORLD_SCENE_ID);
    }
}