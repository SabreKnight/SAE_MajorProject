using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using Unity.Netcode;

public class PlayerHealth : Health_BaseClass
{
    private InteractionManager interactionManagerRef;
    private AudioManager audioManager;
    private float TotalHealCooldown = 5f;
    private float CurrentHealCooldown;
    private bool activeHealBool;
    private bool healthIsOwner = false;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TextMeshProUGUI healthText; 
    
    void Start()
    {
        if(IsOwner)
        {
            HealthUpdateText_Rpc(health);
        }
    }

    protected override float HealthGetSet
    {
        get
        {
            return health; 
        }

        set
        {
            health += value;
            Mathf.Clamp(health, 0f, fullhealth);

            if(healthIsOwner == true)
            {
                HealthUpdateText_Rpc(health);
            }

            if(value < 0)
            {
                DamageEffect_PermRPC();    
            }

            if(health <= 0f)
            {
                health = fullhealth;
                CharacterDeath();
            }
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void HealthUpdateText_Rpc(float heal)
    {
        if(IsOwner)
        {
            healthSlider.value = heal;
            healthText.text = "Health: " + heal.ToString();
        }
    }

    protected override void Update()
    {
        if(HealthGetSet < fullhealth && activeHealBool == false)
        {
            StartCoroutine(Passiveheal());
        }
    }

    private IEnumerator Passiveheal()
    {
        activeHealBool = true;
        CurrentHealCooldown = 0f;
        while(CurrentHealCooldown < TotalHealCooldown)
        {
            yield return new WaitForSeconds(1f);
            CurrentHealCooldown += 1f;
        }
        Debug.Log("Player has healed a health point");

        HealthGetSet = 1;
    }

    
    protected override IEnumerator DamageEffect()
    {
        GameManager.Instance.audioManagerSingleton.PlayAudio("Hurt", true);

        Debug.Log("Player has taken damage and is showing a damage effect");
        if(spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = BaseColour;
    }

    protected override void CharacterDeath()
    {
        if(charManagerRef == null)
        {
            Debug.Log("No reference for character manager on object");
        }
        Debug.Log(this.gameObject + " character has died, sending to death manager: ");

        AnalyticsManager.Instance.DeathEvent((Vector2)transform.position);
        charManagerRef.CharacterDied(this);
    }

    public override void CharacterSpawn(I_DeathManager deathManager)
    {
        charManagerRef = deathManager;
        if(deathManager is PlayerRespawn PS)
        {
            transform.position = PS.gameObject.transform.position;
        }

        health = fullhealth;
        HealthGetSet = 0;
    }

    public void SetupHealthUI()
    {
        Debug.Log("Player object ownership status is: " + this.gameObject.GetComponent<NetworkObject>().IsOwner);
        if(this.gameObject.GetComponent<NetworkObject>().IsOwner)
        {
            healthSlider = GameManager.Instance.UIManagerSingleton.playerHealthSlider;
            healthText = GameManager.Instance.UIManagerSingleton.playerHealthText;
            Debug.Log("Player Health UI references assigned");
            healthIsOwner = true;
        }
        else
        {
            healthIsOwner = false;
            Debug.Log("player object is not owned on this client, and so PLayer UI has not been assigned");
        }
    }
}
