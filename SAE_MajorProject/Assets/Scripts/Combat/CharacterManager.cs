using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Unity.Netcode;

public class CharacterManager : NetworkBehaviour, I_DeathManager
{
    [SerializeField] private int managerCount = 3;
    [SerializeField] private int ActiveCharacterCount = 2;
    [SerializeField] private List<Health_BaseClass> CharacterQueue;
    
    private float playerCheckRadius = 10f;
    [SerializeField] private float CharacterSpawnOffset = 5;
    private float SpawnInterval = 4;
    private GameObject Playerobj;

    private bool activeQueue = true;

    public void CharacterDied(Health_BaseClass characterHealth)
    {
        //if(IsServer)
        //{
            StartCoroutine(CharacterDeath(characterHealth));
        //}
    }

    private IEnumerator CharacterDeath(Health_BaseClass characterHealth)
    {
        Debug.Log(characterHealth.gameObject + " Has started death cooldown");
        float cooldown = characterHealth.DeathCoolDown;
        characterHealth.enemyActionManager.ChangeState(3);
        yield return new WaitForSeconds(10f);
        CharacterQueue.Add(characterHealth);
        Debug.Log(characterHealth.gameObject + " Has entered the spawn pool");
    }

    private IEnumerator SpawnCharacter()
    {
        //if(!IsServer)
        //{
        //    yield return null;
        //}

        activeQueue = true;
        Health_BaseClass characterHealth = CharacterQueue[0];
        characterHealth.gameObject.transform.position = new Vector3(transform.position.x + Random.Range(-CharacterSpawnOffset, CharacterSpawnOffset), transform.position.y + Random.Range(-CharacterSpawnOffset, CharacterSpawnOffset), transform.position.z);
        Debug.Log("Spawning " + characterHealth.gameObject + " at: " + characterHealth.gameObject.transform.position);
        characterHealth.CharacterSpawn(this as I_DeathManager);
        CharacterQueue.RemoveAt(0);
        activeQueue = false;
        yield return null;
    }

    private void Start()
    {
        
        activeQueue = true;
        foreach(Health_BaseClass character in CharacterQueue)
        {
            character.charManagerRef = this as I_DeathManager;
            character.enemyActionManager.ChangeState(3);
            Debug.Log(character.gameObject + " has been initialised in character manager");
        }
        activeQueue = false;
    }

    private void Update()
    {
        //if(!IsServer)
        //{
        //    return;
        //}

        if(!activeQueue && CharacterQueue.Count > managerCount - ActiveCharacterCount)
        {
            StartCoroutine(SpawnCharacter());
        }
    }

    private void OnDrawGizmos()
    {
        //Gizmos.color = Color.Brown;
        
        //Gizmos.DrawWireSphere(transform.position, radius);
    }
}
