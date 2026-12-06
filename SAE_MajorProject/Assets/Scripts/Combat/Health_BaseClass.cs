using System.Collections;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Health_BaseClass : NetworkBehaviour, I_Dammageable, I_HitObject
{
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected Color BaseColour = new Color(1f, 1f, 1f, 1f);
    [SerializeField] protected float fullhealth = 10;
    [SerializeField] protected float health = 10;
    [SerializeField] protected float KnockbackMult = 1f;

    [Header("Death")]
    public float DeathCoolDown = 2f;
    [SerializeField] public I_DeathManager charManagerRef;
    [SerializeField] protected Item DeathDrop;
    [SerializeField] protected int DropAmount;
    [SerializeField] protected int randDropVariation = 3;
    public EnemyActionManager enemyActionManager;

    [Header("Invulnurability")]
    [SerializeField] protected float InvultimerCount = 0.2f;
    [SerializeField] protected float invulCurrentTime;
    [SerializeField] protected bool invulBool;
    


    protected virtual void Update()
    {
        
    }
    protected virtual float HealthGetSet
    {
        get
        {
            return health; 
        }

        set
        {
            health += value;

            Mathf.Clamp(health, 0f, fullhealth);

            if(value < 0)
            {
                DamageEffect_PermRPC();    
            }

            if(health <= 0f)
            {
                health = fullhealth;
                CharacterDeath_Rpc();
            }
        }
    }

    public void HitObjectMethod(Item Weapon, Vector3 hitDirection)
    {
        Debug.Log("attempting to hit using tool");
        Damaged(Weapon.attackStats, hitDirection);
    }

    public void Damaged(AttackStats attackStats, Vector3 hitDirection)
    {
        if(!IsServer)
        {
            Debug.Log("interacting with health while not a server");
            return;
        }

        Vector3 KnockbackDirection = (transform.position - hitDirection).normalized * attackStats.KnockbackMult;

        //transform.position += KnockbackDirection * KnockbackMult;

        if(invulBool == true)
        {
            Debug.Log("Invulnerability is currently active on: " + this);
            return;    
        }
        

        float DamageValue = attackStats.CalculateAttack(1f);
        Debug.Log(this.gameObject + " took: " + DamageValue + " damage");
        CharDamage_Rpc(DamageValue);
    }

    [Rpc(SendTo.Server)]
    protected virtual void CharDamage_Rpc(float DamageValue)
    {
        StartCoroutine(InvulTimer());
        HealthGetSet =  DamageValue * -1;
    }

    [Rpc(SendTo.ClientsAndHost)]
    protected virtual void DamageEffect_PermRPC()
    {
        Debug.Log("Character took damage on client side");
        StartCoroutine(DamageEffect());
    }
    

    protected virtual IEnumerator DamageEffect()
    {
        if(spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = BaseColour;
    }

    protected virtual IEnumerator InvulTimer()
    {
        invulBool = true;
        invulCurrentTime = InvultimerCount;

        while(invulCurrentTime >= 0)
        {
            invulCurrentTime -= 0.1f;
            yield return new WaitForSeconds(0.1f);
        }

        invulBool = false;
        yield return null;
    }

    //[Rpc(SendTo.Server)]
    protected virtual void CharacterDeath_Rpc()
    {
        if(charManagerRef == null)
        {
            Debug.Log("No reference for character manager on object");
        }
        Debug.Log(this.gameObject + " character has died, sending to death manager: ");

        GetComponent<SpriteRenderer>().enabled = false;
        Dropitem_Rpc();
        if(enemyActionManager != null)
        {
            enemyActionManager.ChangeState(3);    
        }

        AnalyticsManager.Instance.KillCount ++;

        charManagerRef.CharacterDied(this);
    }

    [Rpc(SendTo.Server)]
    protected virtual void Dropitem_Rpc()
    {
        if(DeathDrop != null && IsServer)
        {
            int newdropAmount = Random.Range(DropAmount - randDropVariation, DropAmount + randDropVariation);
            InstantiatedItem dropitem = new InstantiatedItem(DeathDrop, DropAmount);
            NetworkObject DropObject = GameManager.Instance.itemDropPool.GetItemDropFunction(transform.position);
            int dropDirection = ((int)Random.Range(0,2) * 2) - 1;
            DropObject.GetComponent<PickUpItem>().SetupObject(dropitem, dropDirection);
        }
    }

    
    public virtual void CharacterSpawn(I_DeathManager deathManager)
    {
        //if(!IsServer)
        //{
        //    return;
        //}

        charManagerRef = deathManager;
        GetComponent<SpriteRenderer>().enabled = true;
        health = fullhealth;

        if(enemyActionManager != null)
        {
            enemyActionManager.ChangeState(0);
        }

        Debug.Log(this.gameObject + " has been spawned with: " + health + " health death manager as: " + charManagerRef);
    }
}
