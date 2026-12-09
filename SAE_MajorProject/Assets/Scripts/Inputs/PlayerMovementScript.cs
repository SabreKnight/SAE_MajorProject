using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementScript : NetworkBehaviour
{
    [SerializeField] private Rigidbody2D rigidbodyRef;
    [SerializeField] private float movementSpeed = 1f;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private bool flipbool;

    void Awake()
    {
        if(rigidbodyRef == null)
        {
            rigidbodyRef = GetComponent<Rigidbody2D>();
        }
    }

    [Rpc(SendTo.Server)]
    public void MovePlayer_Rpc(Vector2 moveDirection, float SprintValue)
    {
        if(!IsServer)
        {
            Debug.Log("attempting to send movement data to client");
            return;
        }

        animator.SetFloat("Speed", Mathf.Abs(moveDirection.x) + Mathf.Abs(moveDirection.y));
        SetFlip_Rpc(moveDirection.x);
        
        if(moveDirection == Vector2.zero)
        {
            rigidbodyRef.linearVelocity = Vector2.zero;
            return;    
        }

        Debug.Log("player is moving on the server");
        
        
        //Debug.Log("Moving player: " + moveDirection);
        MovePlayer(moveDirection, SprintValue);
    }

    public void MovePlayer(Vector2 moveDirection, float SprintValue)
    {
        rigidbodyRef.MovePosition((Vector2)transform.position + (moveDirection * SprintValue * movementSpeed));
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SetFlip_Rpc(float moveDirection)
    {
        if(moveDirection == 0)
        {
            return;
        }

        bool tempbool = flipbool;

        if(moveDirection < 0)
        {
            flipbool = true;
        }
        else
        {
            flipbool = false;
        }

        if(tempbool != flipbool)
        {
            spriteRenderer.flipX = flipbool;
        }
    }
}
