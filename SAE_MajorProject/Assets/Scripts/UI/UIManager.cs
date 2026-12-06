using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using UnityEditor;
using TMPro;
//using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{

    [Header ("Player UI Refs")]

    public Slider playerHealthSlider;
    public TextMeshProUGUI playerHealthText; 
    public Grid playerGridRef;

    [Header ("Other refs")]
    public InventoryManager inventory;
    [SerializeField] private GameObject InventoryPanelObject;
    [SerializeField] private GameObject HotPanelObject;
    [SerializeField] private GameObject InteractPanelObject;
    [SerializeField] private GameObject MenuPanelObject;

    [Header ("Panel Lists")]
    [SerializeField] public List<UI_itemPanel> UI_InventoryPanels;
    [SerializeField] public List<UI_itemPanel> UI_HotInventoryPanels;
    [SerializeField] private List<UI_itemPanel> UI_GameInventoryPanels;
    [SerializeField] public List<UI_itemPanel> UI_InteractPanels;
    [SerializeField] public List<Image> UI_rewardPanels;

    [SerializeField] public I_InteractObject currentInteraction;

    private bool OpenInventoryBool = true;
    private bool OpenMenuBool = false;

    public void EnableUI(InventoryManager inventoryreference)
    {
        Debug.Log("Enabling UI as client Player has Spawned in");
        inventory = inventoryreference;
        SetUpPanel();
    }
    
    public void SetUpPanel()
    {
        OpenInventoryBool = false;
        InventoryPanelObject.SetActive(false);
        HotPanelObject.SetActive(false);
        InteractPanelObject.SetActive(false);
        MenuPanelObject.SetActive(false);
        OpenMenuBool = false;

        for(int i = 0; i < UI_InventoryPanels.Count; i++)
        {
            UI_InventoryPanels[i].inventoryIndexInt = i;
        }
        for (int i = 0; i < UI_HotInventoryPanels.Count; i++)
        {
            UI_HotInventoryPanels[i].instantiatedItem = inventory.HotInventoryList[i];
        }
        
        for (int i = 0; i < UI_GameInventoryPanels.Count; i++)
        {
            UI_GameInventoryPanels[i].instantiatedItem = inventory.HotInventoryList[i];

            if(inventory.HotInventoryList[i].itemType != null)
            {
                UI_GameInventoryPanels[CalculateOffset(i)].UpdatePanel(inventory.HotInventoryList[i]);   // updates game UI to match hot panels
            }
            else
            {
                UI_GameInventoryPanels[CalculateOffset(i)].EmptyPanel();
            }
        }
    }

    public bool InventoryinputButton()
    {
        if(!OpenInventoryBool)
        {
            Debug.Log("Player opened the inventory panel");
            OpenInventoryBool = true;
            OpenInventoryPanel();
            return true;
        }
        else
        {
            closePanels();
            return false;
        }
    }

    private void closePanels()
    {
        Debug.Log("Player closed the inventory panel");
        OpenInventoryBool = false;
        InventoryPanelObject.SetActive(false);
        HotPanelObject.SetActive(false);
        InteractPanelObject.SetActive(false);
    }

    private void OpenInventoryPanel()
    {
        InventoryPanelObject.SetActive(true);
        HotPanelObject.SetActive(true);
        inventory.UpdateLookup();
        //inventory.UpdateHotPanels();
        UpdatePanels();
    }

    public bool InteractPanelButton(I_InteractObject interactable)
    {
        if(!OpenInventoryBool)
        {
            Debug.Log("Player opened the interactable object panel");
            OpenInventoryBool = true;
            InventoryPanelObject.SetActive(true);
            InteractPanelObject.SetActive(true);
            inventory.UpdateLookup();
            currentInteraction = interactable;
            UpdatePanels();

            return true;
        }
        else
        {
            OpenInventoryBool = false;
            currentInteraction = null;

            return false;
        }
    }

    public void CloseInteractPanel()
    {
        InventoryPanelObject.SetActive(false);
        InteractPanelObject.SetActive(false);
        Debug.Log("Player closed interact panel");
    }

    public InstantiatedItem FindHotPanelItem(UI_itemPanel panelref)
    {
        for (int i = 0; i < UI_HotInventoryPanels.Count; i++)
        {
            if(UI_HotInventoryPanels[i] == panelref)
            {
                return inventory.HotInventoryList[i];
            }
        }

        return null;
    }

    public void UpdatePanels()
    {
        for(int i = 0 ; i < UI_InventoryPanels.Count; i++)
        {
            if(inventory.InventoryList[i].itemType != null)
            {
                UI_InventoryPanels[i].UpdatePanel(inventory.InventoryList[i]);
            }
            else
            {
                UI_InventoryPanels[i].EmptyPanel();
            }
        }

        for(int i = 0 ; i < UI_HotInventoryPanels.Count; i++)
        {
            if(inventory.HotInventoryList[i].itemType != null)
            {
                UI_HotInventoryPanels[i].UpdatePanel(inventory.HotInventoryList[i]);
                UI_GameInventoryPanels[CalculateOffset(i + 1)].UpdatePanel(inventory.HotInventoryList[i]);   // updates game UI to match hot panels
            }
            else
            {
                UI_HotInventoryPanels[i].EmptyPanel();
                UI_GameInventoryPanels[CalculateOffset(i + 1)].EmptyPanel();
            }
        }
        
    }

    private int CalculateOffset(int baseValue)
    {
        int HotOffset = baseValue - inventory.itemIndexOffset;
        if(HotOffset >= UI_GameInventoryPanels.Count)    // wraps the value so it doesn't go outside list index range
        {
            HotOffset -= UI_GameInventoryPanels.Count;
        }
        if(HotOffset < 0)
        {
            HotOffset += UI_GameInventoryPanels.Count;
        }

        return HotOffset;
    }

    public void SwapSelected(int firstIndex, int secondIndex)
    {
        bool firstSelected = UI_InventoryPanels[firstIndex].BoolgetSet;
        bool secondSelected = UI_InventoryPanels[secondIndex].BoolgetSet;

        UI_InventoryPanels[firstIndex].BoolgetSet = secondSelected;
        UI_InventoryPanels[secondIndex].BoolgetSet = firstSelected;

        UpdatePanels();
    }

    
    public void ScrollHotInventory(float scrollValue)
    {
        //inventory.SyncNetworkhotlists();
        inventory.ScrollHotItems_Rpc(scrollValue);
        UpdatePanels();

    }

    public bool OpenEscMenu()
    {
        if(!OpenMenuBool)
        {
            Debug.Log("Menu openned");
            MenuPanelObject.SetActive(true);
            OpenMenuBool = true;
            return true;
        }
        else
        {
            Debug.Log("Menu closed");
            MenuPanelObject.SetActive(false);
            OpenMenuBool = false;
            return false;
        }
    }

    [Header("Unnecessary Toggle")]
    [SerializeField] private bool UnneccessaryTogglebool;
    [SerializeField] private List<GameObject> UnneccessaryToggleList;

    public void UnneccessaryToggle()
    {
        UnneccessaryTogglebool = !UnneccessaryTogglebool;
        foreach(GameObject item in UnneccessaryToggleList)
        {
            item.SetActive(UnneccessaryTogglebool);
        }
    }



}
