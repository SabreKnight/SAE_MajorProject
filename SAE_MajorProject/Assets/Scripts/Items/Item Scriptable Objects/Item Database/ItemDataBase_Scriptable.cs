using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu (fileName = "ItemDatabase", menuName = "Inventory/Database")]
public class ItemDataBase_Scriptable : ScriptableObject
{
    [SerializeField]
    public Dictionary<string, Item> ItemDatabaseList = new Dictionary<string, Item>();
}
