using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;

public class ItemDropPool : NetworkBehaviour
{
    [SerializeField] private List<PickUpItem> itemDropPoolList;

    // must be done via the server
    public NetworkObject GetItemDropFunction(Vector3 DropLocation)
    {
        if(!IsServer)
        {
            return null;
        }

        PickUpItem dropitem = GetFromPool();
        if(dropitem == null)
        {
            return null;
        }
        else
        {
            NetworkObject netObj = dropitem.GetComponent<NetworkObject>();
            netObj.transform.position = DropLocation;
            return netObj; // swap this for final references
        }
    }

    private PickUpItem GetFromPool()
    {
        foreach(PickUpItem drop in itemDropPoolList)
        {
            if(drop.currentDropState == PickUpItem.DropPickUpState.deactive)
            {
                return drop;
            }
        }

        return null;
    }

    public void ReturnToPool(NetworkObjectReference DropObj)
    {
        
    }
}
