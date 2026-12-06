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

public class MultiplayerManager : NetworkBehaviour
{

    [SerializeField] private NetworkObject playerNetPrefab;
    [SerializeField] private List<NetworkObject> playerobjectList = new List<NetworkObject>();
    [SerializeField] private float SpawnLocationVariance = 3;
    private Vector3 BaseSpawnLocation = Vector3.zero;
    public string joinCode;
    public TextMeshProUGUI JoinText;
    

    // upon the network being created
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (!NetworkManager.IsServer)
        {
            return;
        }
            
        NetworkManager.OnClientConnectedCallback += OnClientConnectedCallback;
    }

    // upon the network being despawned.
    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        
        NetworkManager.OnClientConnectedCallback -= OnClientConnectedCallback;
    }

    private void OnClientConnectedCallback(ulong ClientID)
    {
        Debug.Log("Client Connected: " + ClientID);
        SpawnPlayer(ClientID);
    }

    private void SpawnPlayer(ulong ClientID)
    {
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

    public async Task<bool> StartClientWithRelay(string joinCode)
    {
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

    public async Task<string> StartHostWithRelay()
      {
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

}
