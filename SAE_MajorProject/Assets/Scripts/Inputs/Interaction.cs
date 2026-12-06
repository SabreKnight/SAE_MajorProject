using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;

public class InteractionManager : NetworkBehaviour    // attach to player object
{
    public GameObject hitMarker;
    public Vector2 hitMarkerPosition;
    [SerializeField] private Grid grid;
    [SerializeField] public InventoryManager inventory;
    [SerializeField] public PlayerHealth playerHealth;

    [Header("Tool behaviours")]
    public Item helditem;
    public GameObject ToolBehaviourManagerObject;   // this is a prefab which holds the tool behaviour components
    [SerializeField] private ToolBehaviours_BaseClass leftToolbehaviour;
    [SerializeField] private ToolBehaviours_BaseClass rightToolbehaviour;
    private List<I_HitObject> hitMarkerOutputArray;

    private Vector3 markerOffset = new Vector3(0.5f, 0.5f, 0);

    public void Start()
    {
        if(playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealth>();
        }

        if(!IsOwner)
        {
            hitMarker.GetComponent<SpriteRenderer>().enabled = false;
            //Debug.Log("Hit marker deactivated on other clients");
        }

        SetGridref();
    }

    [Rpc(SendTo.Server)]
    public void LeftClick_Rpc()
    {
        if(helditem == null || ToolBehaviourManagerObject == null)  // checks if there is an object and tool behaviour to use
        {
            return;
        }

        switch(helditem.type)   // checks what type of object is beign used 
        {
            case UseType.Tool:  // currently held object is a tool
            {
                //Debug.Log("Player attempted to use the Tool: " + helditem.ItemName);
                hitMarkerOutputArray = leftToolbehaviour.ToolClickMethod(hitMarkerPosition);
                UseTools(hitMarkerOutputArray);
                return;
            }
            case UseType.Weapon:
            {
                hitMarkerOutputArray = leftToolbehaviour.ToolClickMethod(hitMarkerPosition);
                UseWeapon(hitMarkerOutputArray);
                return;
            }
            default:
            {
                Debug.Log("No specified item has been selected");
                return;
            }
        }


    }

    public void UseTools(List<I_HitObject> hitarray)
    {
        bool hitSuccess = false;
        if(hitarray == null )
        {
            Debug.Log("No hittable objects found in array");    
        }

        for (int i = 0; i < hitarray.Count; i++)
        {
            //Debug.Log();
            I_HitObject hit = hitarray[i];
            if(hit != null)
            {
                if(hit == (playerHealth as Health_BaseClass) as I_HitObject)
                {
                    Debug.Log("trying to hit self");
                    continue;
                }
                    Debug.Log("using: " + helditem + " to hit: "  + hit);

                    if(hit is Health_BaseClass healthclass)
                    {
                        healthclass.Damaged(helditem.attackStats, transform.position);
                        
                    }
                    else if(hit is HarvestObjects harvestObject)
                    {
                        
                        harvestObject.HitObjectMethod(helditem, transform.position);
                    }
                    
                    GameManager.Instance.audioManagerSingleton.PlayAudio("Hit", true);
                    hitSuccess = true;
                
            }
            else
            {
                Debug.Log("No hittable object reference to use tool on: " + hitarray[i]);
            }
        }

        if(hitSuccess != true)
        {
            GameManager.Instance.audioManagerSingleton.PlayAudio("Whoosh", true);
        }
        
    }

    public void UseWeapon(List<I_HitObject> hitarray)
    {
        if(hitarray == null )
        {
            Debug.Log("No hittable objects found in array");    
        }

        for (int i = 0; i < hitarray.Count; i++)
        {
            //Debug.Log();
            I_HitObject hit = hitarray[i] as I_HitObject;
    
            if(hit == (playerHealth as Health_BaseClass) as I_HitObject)
            {
                Debug.Log("trying to hit self");
                continue;
            }

            else
            {
                if(hit is I_Dammageable hitdamage)
                {
                    if(hit != null)
                    {
                        
                        Debug.Log("using: " + helditem + " to hit: "  + hit);
                        hitdamage.Damaged(helditem.attackStats, transform.position);
                        
                    }
                    else
                    {
                        Debug.Log("No hittable object reference to use tool on: " + hitarray[i]);
                    }
                
            }
            }
        }
    }

    [Rpc(SendTo.Everyone)]
    public void MoveHitmarker_Rpc(Vector2 LookDirection)
    {
        Vector3Int LookVectInt = (Vector3Int)Vector2Int.RoundToInt(LookDirection);
        Vector3Int hitVector =  grid.WorldToCell(this.gameObject.transform.position) + LookVectInt;
        hitMarkerPosition = (Vector3)hitVector + markerOffset;
        hitMarker.transform.position = hitMarkerPosition;
    }

    public bool InteractkeyMethod()
    {
        Collider2D[] collArray = new Collider2D[10];
        collArray = Physics2D.OverlapBoxAll((Vector2)hitMarkerPosition, Vector2.one, 0f);

        Debug.Log("Attempting to interact with object");
        foreach(Collider2D coll in collArray)
        {
            if(coll.gameObject.TryGetComponent<I_InteractObject>(out I_InteractObject hitObj) && coll != null)
            {
                return hitObj.InteractObjectMethod();
            }
        }
        
        Debug.Log("No object to interact with");
        return false;
    }

    public void DropheldObject()
    {
        if(inventory.helditem == null || inventory.helditem.itemType == null)
        {
            Debug.Log("Attempting to drop no held item");
            return;
        }

        int currentStackSize = inventory.helditem.currentStackSize;
        if(inventory.RemoveItemFromInventory(inventory.helditem, inventory.helditem.currentStackSize))
        {
            SpawnDrop_Rpc(currentStackSize);
            inventory.SyncNetworkhotlists();
        }
        
    }

    [Rpc(SendTo.Server)]
    private void SpawnDrop_Rpc(int currentStackSize)
    {
        if(IsServer)
        {
            NetworkObject DropObject = GameManager.Instance.itemDropPool.GetItemDropFunction(transform.position);
            InstantiatedItem dropitem = new InstantiatedItem(helditem, currentStackSize);
            
            DropObject.GetComponent<PickUpItem>().SetupObject(dropitem, Mathf.Sign(hitMarkerPosition.x - transform.position.x));
            Debug.Log(dropitem.currentStackSize + " number of " + helditem.ItemName + " has been dropped by player");
        }
    }

    [Rpc(SendTo.Everyone)]
    public void SetheldObject_Rpc(string itemName)
    {
        Item newHeld = GameManager.Instance.itemDataBase.GetItemReference(itemName);

        Debug.Log("attempting to set new held object in interaction window");
        if(newHeld == helditem)
        {
            Debug.Log("new held object is the same as old held object");
            return;
        }

        if(ToolBehaviourManagerObject != null )
        {
            Debug.Log("removing tool behaviour: " + ToolBehaviourManagerObject);
            DestroyImmediate(ToolBehaviourManagerObject);

            ToolBehaviourManagerObject = null;
            leftToolbehaviour = null;
            rightToolbehaviour = null;
        }

        if(newHeld == null)
        {
            Debug.Log("new held object being set is a null object");
            helditem = null;
            return; 
        }

        helditem = newHeld;
        Debug.Log("new held object in interaction window is: " + helditem);

        if(newHeld.ToolbehaviourManagerObject == null)
        {
            Debug.Log("New object does not have tool behaviours");
            return;
        }

        ToolBehaviours_BaseClass[] toolbehaviour = newHeld.ToolbehaviourManagerObject.GetComponents<ToolBehaviours_BaseClass>();
        Debug.Log("new tool behaviours are: " + toolbehaviour[0]);

        if(toolbehaviour[0] != leftToolbehaviour && toolbehaviour[0] != rightToolbehaviour)
        {
            ToolBehaviourManagerObject = Instantiate(newHeld.ToolbehaviourManagerObject, transform.position, Quaternion.identity, this.transform);

            foreach(ToolBehaviours_BaseClass behaviour in toolbehaviour)
            {
                if(behaviour.PrimaryAction)
                {
                    leftToolbehaviour = behaviour;
                    leftToolbehaviour.tooltype = newHeld;
                    Debug.Log("swapped primary tool behaviour to: " + behaviour);
                }
                else
                {
                    rightToolbehaviour = behaviour;
                    rightToolbehaviour.tooltype = newHeld;
                    Debug.Log("swapped Secondary tool behaviour to: " + behaviour);
                }
            }
        }
    }

    public void SetGridref()
    {
        //if(this.gameObject.GetComponent<NetworkObject>().IsOwner)
        //{
            grid = GameManager.Instance.UIManagerSingleton.playerGridRef;
        //}
        //else
        //{
            Debug.Log("Attempting to assign grid reference to object not owned by client");
        //}
    }

}
