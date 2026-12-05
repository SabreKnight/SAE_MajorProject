using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu (fileName = "ItemDatabase", menuName = "Inventory/Database")]
public class ItemDataBase_Scriptable : ScriptableObject
{
    public Dictionary<string, Item> ItemDatabaseList;

    public List<Item> ItemDatabaseList_NonKey;

    public Item GetItemReference(string itemName)
    {
        if(string.IsNullOrEmpty(itemName) || itemName == "null")
        {
            return null;
        }

        if(ItemDatabaseList == null)
        {
            Debug.Log("No dictionary reference found, creating a new dictionary");
            ItemDatabaseList = new Dictionary<string, Item>();
        }

        Item returnItem = null;
        if(ItemDatabaseList.TryGetValue(itemName, out returnItem))
        {
            return returnItem;
        }
        else
        {
            foreach(Item item in ItemDatabaseList_NonKey)
            {
                if(item.ItemName == itemName)
                {
                    ItemDatabaseList.Add(item.ItemName, item);
                    return item;
                }
            }
            
            Debug.Log("item reference does not exist in the item database");
            return null;
        }
    }

    private void CheckDatabase()
    {
        
        foreach(KeyValuePair<string, Item> dict in ItemDatabaseList)
        {
            
        }
    }

}
