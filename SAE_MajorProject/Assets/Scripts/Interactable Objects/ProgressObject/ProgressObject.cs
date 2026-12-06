using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ProgressObject : NetworkBehaviour, I_InteractObject
{
    [SerializeField] private UIManager UIManagerRef;
    private bool activeInteraction = false;
    [SerializeField] public List<QuotaClass> ProgressQuotaList;
    [SerializeField] public QuotaClass currentQuota;
    [SerializeField] private int currentQuestindex = 0;
    [SerializeField] private bool achievedQuota = false;
    private bool FinishList = false;

    private void OnEnable()
    {
        UIManagerRef = GameManager.Instance.UIManagerSingleton;
    }

    private void Start()
    {
        currentQuota = ProgressQuotaList[currentQuestindex];
        //currentQuota.completedquotaArray = new List<bool>();
    }

    public bool InteractObjectMethod()
    {
        Debug.Log("Progress object has been interacted with");
        
        if(UIManagerRef.InteractPanelButton(this))
        {
            activeInteraction = true;
            ActivateProgressObject();
            return true;
        }
        else
        {
            activeInteraction = false;
            DeactivateProgressObject();
            ServerDeactivateProgressObject_Rpc();
            return false;
        }
    }

    private void ActivateProgressObject()
    {
        SetQuest();
        Debug.Log("object activated");
    }

    private void DeactivateProgressObject()
    {

        Debug.Log("object De-activated");
        UIManagerRef.CloseInteractPanel();
    }

    [Rpc(SendTo.Server)]
    private void ServerDeactivateProgressObject_Rpc()
    {
        CheckQuotas();
        if(achievedQuota == true)
        {
            achievedQuota = false;
            FinishCurrentQuota();
        }
    }

    private void SetQuest()
    {
        if(currentQuestindex >= ProgressQuotaList.Count)
        {
            FinishQuotaList();
            return; 
        }

        currentQuota = ProgressQuotaList[currentQuestindex];
        currentQuota.completedquotaArray = new List<bool>();

        for(int i = 0; i <  UIManagerRef.UI_InteractPanels.Count; i++)
        {
            if(i >= currentQuota.quotaitemList.Count)
            {
                UIManagerRef.UI_InteractPanels[i].EmptyPanel();
            }
            else
            {
                UIManagerRef.UI_InteractPanels[i].UpdatePanel(currentQuota.quotaitemList[i]);
                if(currentQuota.quotaitemList[i].currentStackSize >= currentQuota.quotaitemList[i].quotaCount)
                {
                    currentQuota.completedquotaArray.Add(true);
                }
                else
                {
                    
                currentQuota.completedquotaArray.Add(false);
                }
            }
        }

        for(int i = 0; i < UIManagerRef.UI_rewardPanels.Count; i++) // shows all item rewards
        {
            if(i >= currentQuota.RewardItemList.Count)
            {
                UIManagerRef.UI_rewardPanels[i].gameObject.SetActive(false);
            }
            else
            {
                UIManagerRef.UI_rewardPanels[i].gameObject.SetActive(true);
                UIManagerRef.UI_rewardPanels[i].sprite = currentQuota.RewardItemList[i].itemType.inventorySprite;
            }
        }
    }

    private void FinishQuotaList()
    {
        Debug.Log("Player has won the game");
        GameManager.Instance.sceneChanger.ChangeScene(2);
    }

    
    private void FinishCurrentQuota()
    {
        if(IsClient)
        {
            GameManager.Instance.audioManagerSingleton.PlayAudio("Victory", false);
        }

        if(!IsServer)
        {
            return;
        }

        achievedQuota = false;
        Debug.Log("Giving quota rewards X" + GameManager.Instance.PlayerCount);

        foreach(InstantiatedItem item in currentQuota.RewardItemList)
        {
            for(int I = 0; I < GameManager.Instance.PlayerCount; I++)
            {

                NetworkObject DropObject = GameManager.Instance.itemDropPool.GetItemDropFunction(transform.position);
                int dropDirection = ((int)Random.Range(0,2) * 2) - 1;
                DropObject.GetComponent<PickUpItem>().SetupObject(item , dropDirection);

            }
        }
        
        //AnalyticsManager.Instance.MileStoneCompletionEvent(currentQuestindex);
        UpdateQuotaValues_Rpc();

        if(currentQuestindex >= ProgressQuotaList.Count)
        {
            FinishQuotaList();
        }
    }

    [Rpc(SendTo.Everyone)]
    private void UpdateQuotaValues_Rpc()
    {
        currentQuota = null;
        currentQuestindex ++;
    }

    public int DepositItem(InstantiatedItem item, int panelIndex)
    {
        InstantiatedItem Quotaitem = ProgressQuotaList[currentQuestindex].quotaitemList[panelIndex];
        if(item.itemType == Quotaitem.itemType)
        {
            Quotaitem.currentStackSize += item.currentStackSize;
            
            if(Quotaitem.currentStackSize >= Quotaitem.quotaCount)
            {
                int leftover = Quotaitem.currentStackSize - Quotaitem.quotaCount;
                Quotaitem.currentStackSize = Quotaitem.quotaCount;
                currentQuota.completedquotaArray[panelIndex] = true;
                UpdateServerQuota_Rpc(panelIndex, Quotaitem.currentStackSize);
                UIManagerRef.UI_InteractPanels[panelIndex].UpdatePanel(currentQuota.quotaitemList[panelIndex]);
                Debug.Log("Quota has been fulfilled");
                return leftover;
            }

            UIManagerRef.UI_InteractPanels[panelIndex].UpdatePanel(Quotaitem);
            Debug.Log("depositing all " + item.currentStackSize + " of " + item.itemType);
            return 0;
        }
        else
        {
            Debug.Log("Deposited item is not that same type as the quota type");
            return item.currentStackSize;
        }
    }

    [Rpc(SendTo.Server)]
    private void UpdateServerQuota_Rpc(int panelIndex, int itemCount)
    {
        if(!IsServer)
        {
            return;
        }

        InstantiatedItem Quotaitem = ProgressQuotaList[currentQuestindex].quotaitemList[panelIndex];
        Quotaitem.currentStackSize = itemCount;
        if(Quotaitem.currentStackSize >= Quotaitem.quotaCount)
        {
            currentQuota.completedquotaArray[panelIndex] = true;
            CheckQuotas();
        }

    }

    private void CheckQuotas()
    {
        if(!IsServer)
        {
            return;
        }

        foreach(bool check in currentQuota.completedquotaArray)
        {
            if(check == false)
            {
                Debug.Log("Not all quotas fulfilled");
                return;
            }
        }

        Debug.Log("All quotas for this progression level acheived");
        achievedQuota = true;

    }
}
