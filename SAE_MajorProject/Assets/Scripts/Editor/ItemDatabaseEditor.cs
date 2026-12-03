using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public class ItemDatabaseEditor : EditorWindow
{
    private static Item CurrentItemType;
    private static string currentItemName;
    private static ItemDataBase_Scriptable itemDataBase;

    [MenuItem("Major Project/Item Database")]
    public static void ShowWindow()
    {
        ItemDatabaseEditor window = GetWindow<ItemDatabaseEditor>("ItemDataBase Editor" );
    }

    void OnGUI()
    {
        Setup();
    }

    void Setup()
    {
        DisplayFields();
        Buttons();
        ShowItems();
    }

    void DisplayFields()
    {
        Item TempCurrentItemType = (Item )EditorGUILayout.ObjectField("Current Item Type", CurrentItemType, typeof(Item), true);

        if(TempCurrentItemType != CurrentItemType)
        {
            CurrentItemType = TempCurrentItemType;
            currentItemName = CurrentItemType.ItemName;    
        }

        currentItemName = EditorGUILayout.TextField("CurrentItemName", currentItemName);
        itemDataBase = (ItemDataBase_Scriptable)EditorGUILayout.ObjectField("Item Database Scriptable", itemDataBase, typeof(ItemDataBase_Scriptable), true);
    }

    void Buttons()
    {
        if (GUILayout.Button("Add Item to Database"))
        {
            AddItem();
        }
        if (GUILayout.Button("Remove Item to Database"))
        {
            RemoveItem();
        }
        if (GUILayout.Button("Add Reference to static Database"))
        {
            ItemDatabase_Static.itemDataBase = itemDataBase;
        }
    }

    void AddItem()
    {
        if(itemDataBase.ItemDatabaseList.ContainsKey(currentItemName))
        {
            Debug.Log("Item is already in database");
            return;
        }
        else
        {
            Debug.Log("Item has been added to database");
            itemDataBase.ItemDatabaseList.Add(currentItemName, CurrentItemType);
            #if UNITY_EDITOR
                EditorUtility.SetDirty(itemDataBase);
                AssetDatabase.SaveAssets();
            #endif
        }
    }

    void RemoveItem()
    {
        if(itemDataBase.ItemDatabaseList.ContainsKey(currentItemName) )
        {
            itemDataBase.ItemDatabaseList.Remove(currentItemName);
            Debug.Log("Item Has been removed");
            #if UNITY_EDITOR
                EditorUtility.SetDirty(itemDataBase);
                AssetDatabase.SaveAssets();
            #endif
            return;
        }
        else
        {
            Debug.Log("Item could not be found in database");
        }
    }

    void ShowItems()
    {

        if(itemDataBase == null )
        {
            EditorGUILayout.LabelField("Cant find database");
            Debug.Log("Cannot fidn database");
            return;
        }

        if(itemDataBase.ItemDatabaseList == null)
        {
            itemDataBase.ItemDatabaseList = new Dictionary<string, Item>();
            Debug.Log("No database dictionary reference was found, so one has been created");
        }

        if(itemDataBase.ItemDatabaseList.Count <= 0)
        {
            
            EditorGUILayout.LabelField("No Items are in the database");
            Debug.Log("no items in databse");
            return;
        }

        foreach(KeyValuePair<string, Item> item in itemDataBase.ItemDatabaseList)
        {
            EditorGUILayout.LabelField("Key: " + item.Key + " | Item Name: " + item.Value.ItemName);
        }
    }
}
