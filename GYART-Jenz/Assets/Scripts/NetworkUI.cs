using UnityEngine;
using Unity.Netcode;

public class NetworkUI : MonoBehaviour
{
    [SerializeField]
    private GameObject networkCanvas;
    [SerializeField]
    GameObject title;

    public void StartHost()
    {
        NetworkManager.Singleton.StartHost();
        title.SetActive(false);
        networkCanvas.SetActive(false);
    }
    public void StartClient()
    {
        NetworkManager.Singleton.StartClient();
        title.SetActive(false);
        networkCanvas.SetActive(false);
    }
}
