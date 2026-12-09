using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Services.Lobbies.Models;
using Unity.VisualScripting;

using System.Threading.Tasks;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;

using TMPro;
using UnityEngine.UI;

public class MultiplayerManager : NetworkBehaviour
{

    [Header("Network Technicals")]

    [SerializeField] public NetworkManager networkManager;
    [SerializeField] private NetworkTransport SingleTransformRef;
    [SerializeField] private NetworkTransport MultiTransformRef;

    [Header("UI Elements")]

    public TextMeshProUGUI JoinText;
    public TMP_InputField JoinField;
    public GameObject UIPanel;
    [SerializeField] private bool GUILayoutUIActive;

    [Header("Other")]

    [SerializeField] private NetworkObject playerNetPrefab;
    [SerializeField] private List<NetworkObject> playerobjectList = new List<NetworkObject>();
    [SerializeField] private float SpawnLocationVariance = 3;
    private Vector3 BaseSpawnLocation = Vector3.zero;
    [SerializeField] private string joinCode;

    #region Spawn Player

    // upon the network being created
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!NetworkManager.IsServer)
        {
            return;
        }
            
        NetworkManager.OnClientConnectedCallback += OnClientConnectedCallback;
        //NetworkManager.OnServerStopped -= OnServerStopped;
    }

    // upon the network being despawned.
    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        
        NetworkManager.OnClientConnectedCallback -= OnClientConnectedCallback;
        //NetworkManager.OnServerStopped -= OnServerStopped;
    }

    private void OnClientConnectedCallback(ulong ClientID)
    {
        Debug.Log("Client Connected: " + ClientID);
        SpawnPlayer(ClientID);
    }

    

    private void SpawnPlayer(ulong ClientID)
    {
        HideUIPanel_Rpc();

        float randX = Random.Range(-SpawnLocationVariance, SpawnLocationVariance);
        float randY = Random.Range(-SpawnLocationVariance, SpawnLocationVariance);

        Vector3 SpawnLocation = BaseSpawnLocation + new Vector3(randX, randY, 0f);
        // creates new game object
        NetworkObject newPlayer = Instantiate(playerNetPrefab, SpawnLocation, Quaternion.identity);
        // assigned game object to player
        newPlayer.SpawnAsPlayerObject(ClientID);
        playerobjectList.Add(newPlayer);

        newPlayer.GetComponent<SetupPlayerRefs>().AssignOwnerClientReferences_Rpc();
        newPlayer.GetComponent<SetupPlayerRefs>().AssignAllClientReferences_Rpc();
        
        GameManager.Instance.ServerPlayerCount_Rpc();
        GameManager.Instance.SetupPlayerSpawn_Rpc(newPlayer);
    }

    #endregion

    #region Authority

    private async Task<bool> StartClientWithRelay()
    {
        joinCode = JoinField.text;
        NetworkManager.NetworkConfig.NetworkTransport = MultiTransformRef;

        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
        {
        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        var allocation = await RelayService.Instance.JoinAllocationAsync(joinCode: joinCode);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "udp"));
        //RelayConnection = true;
        return !string.IsNullOrEmpty(joinCode) && NetworkManager.Singleton.StartClient();
    }

    private async Task<string> StartHostWithRelay()
    {
        NetworkManager.NetworkConfig.NetworkTransport = MultiTransformRef;

        await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
        {
        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(4);
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "udp"));
        joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        //RelayConnection = true;
        JoinText.text = "JoinCode: " + joinCode;
        return NetworkManager.Singleton.StartHost() ? joinCode : null;

    }

    public void StartHost()
    {
        NetworkManager.NetworkConfig.NetworkTransport = MultiTransformRef;
        NetworkManager.Singleton.StartHost();
    }

    public void StartClient()
    {
        //NetworkManager.NetworkConfig.NetworkTransport = MultiTransformRef;
        NetworkManager.Singleton.StartClient();
    }

    public void StartServer()
    {
        NetworkManager.NetworkConfig.NetworkTransport = MultiTransformRef;
        NetworkManager.Singleton.StartServer();
    }

    public void StartSingle()
    {
        NetworkManager.NetworkConfig.NetworkTransport = SingleTransformRef;
        NetworkManager.Singleton.StartHost();
    }

    #endregion

    #region UI Scripts

    private void Awake()
    {
        if(networkManager == null)
        {
            networkManager = FindFirstObjectByType<NetworkManager>();
        }
    }

    private void OnGUI()
    {
        if(GUILayoutUIActive == false)
        {
            return;
        }

        GUILayout.BeginArea(new Rect(10, 10, 300, 300));
        if (!networkManager.IsClient && !networkManager.IsServer)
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

        if (GUILayout.Button("SinglePlayer"))
        {
            StartSingle();
        }

        NonRelay();


        GUILayout.Label("JoinCode:");


        joinCode = GUILayout.TextField(joinCode);

        if (GUILayout.Button("Host with Relay"))
        {
            StartHostWithRelay();
            //joinCode = multman.joinCode;
            
        }

        if (GUILayout.Button("Client with relay")) 
        {
            StartClientWithRelay();
        }
    }

    private void NonRelay()
    {

        if (GUILayout.Button("Host"))
        {
            StartHost();
        }
        
        if (GUILayout.Button("Client")) 
        {    
            StartClient();
        }
        
        if (GUILayout.Button("Server")) 
        {
            StartServer();
        }

        GUILayout.Space(10);
    }

    private void StatusLabels()
    {
        //GUILayout.Label("JoinCode: " + joinCode)
        
        var mode = NetworkManager.Singleton.IsHost ?
        "Host" : NetworkManager.Singleton.IsServer ? "Server" : "Client";
        

        //GUILayout.Label("Transport: " +  NetworkManager.Singleton.NetworkConfig.NetworkTransport.GetType().Name);
        //GUILayout.Label("Mode: " + mode);
    }

    public void SelectRelay(int type)
    {
        switch(type)
        {
            case 1:
            {
                StartHostWithRelay();
                break;
            }
            case 2:
            {
                StartClientWithRelay();
                break;
            }
        }
    }

    public void ChangeJoinCodeText(string edit)
    {
        //joinCode = edit;
        joinCode = JoinField.text;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void HideUIPanel_Rpc()
    {
        UIPanel.SetActive(false);
    }

    #endregion

}
