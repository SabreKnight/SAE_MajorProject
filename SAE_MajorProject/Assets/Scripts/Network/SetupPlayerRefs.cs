using Unity.Netcode;
using UnityEngine;

public class SetupPlayerRefs : NetworkBehaviour
{
    [SerializeField] private InventoryManager inventory;
    [SerializeField] private PlayerHealth playerHealthRef;
    [SerializeField] private InteractionManager playerInteractionManager;

    void OnEnable()
    {
        CheckRefs();        
    }
    private void CheckRefs()
    {
        if(playerHealthRef == null)
        {
            playerHealthRef = GetComponent<PlayerHealth>();
        }

        if(playerInteractionManager == null)
        {
            playerInteractionManager = GetComponent<InteractionManager>();
        }

        if(inventory == null)
        {
            inventory = GetComponent<InventoryManager>();
        }
    }

    [Rpc(SendTo.Owner)]
    public void AssignOwnerClientReferences_Rpc()
    {
        if(!IsOwner)
        {
            Debug.Log("attempting to assign owner references on object that isn't owned by client");
            return;
        }
        CheckRefs();

        playerHealthRef.SetupHealthUI();
        //playerInteractionManager.SetGridref();
        inventory.interactionScript = playerInteractionManager;
        GameManager.Instance.UIManagerSingleton.EnableUI(inventory);

    }

    [Rpc(SendTo.Server)]
    public void AssignAllClientReferences_Rpc()
    {
        inventory.interactionScript = playerInteractionManager;
    }
}
