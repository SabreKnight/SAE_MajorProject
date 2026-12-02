using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;

public class ItemDropPool : NetworkBehaviour
{
    private List<PickUpItem> itemDropPoolList = new List<PickUpItem>();

    // must be done via the server
    public NetworkObject GetItemDropFunction(Vector2 dropLocation)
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
