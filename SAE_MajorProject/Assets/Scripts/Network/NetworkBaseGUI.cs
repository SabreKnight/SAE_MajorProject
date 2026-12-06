using UnityEngine;
using Unity.Netcode;


public class NetworkBaseGUI : MonoBehaviour
{
    [SerializeField] private NetworkManager m_NetworkManager;
    [SerializeField] private MultiplayerManager multman;
    private string joinCode;
    

    private void Awake()
    {
        m_NetworkManager = GetComponent<NetworkManager>();
    }

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 300));
        if (!m_NetworkManager.IsClient && !m_NetworkManager.IsServer)
        {
            StartButtons();
        }
        else
        {
            StatusLabels();

            //SubmitNewPosition();
        }

        GUILayout.EndArea();
    }
    private void StartButtons()
    {

        //NonRelay();

        //GUILayout.Space(20);

        GUILayout.Label("JoinCode:");
        joinCode = GUILayout.TextField(joinCode);
        if (GUILayout.Button("Host with Relay"))
        {
            multman.StartHostWithRelay();
            //joinCode = multman.joinCode;
            
        }

        if (GUILayout.Button("Client with relay")) 
        {
            multman.StartClientWithRelay(joinCode);
        }
    }

    public void NonRelay()
    {
        if (GUILayout.Button("Host")) NetworkManager.Singleton.StartHost();
        if (GUILayout.Button("Client")) NetworkManager.Singleton.StartClient();
        if (GUILayout.Button("Server")) NetworkManager.Singleton.StartServer();
    }

    private void StatusLabels()
    {
        //GUILayout.Label("JoinCode: " + joinCode)
        
        var mode = NetworkManager.Singleton.IsHost ?
            "Host" : NetworkManager.Singleton.IsServer ? "Server" : "Client";
        

        //GUILayout.Label("Transport: " +  NetworkManager.Singleton.NetworkConfig.NetworkTransport.GetType().Name);
        //GUILayout.Label("Mode: " + mode);
    }
}
