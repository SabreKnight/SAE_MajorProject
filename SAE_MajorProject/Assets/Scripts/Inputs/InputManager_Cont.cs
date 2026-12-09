using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.Netcode;

// input manager is a controller in controller, model, view networking framework
public class InputManager_Cont : MonoBehaviour
{
    public InputActionAsset InputAction;
    public PlayerMovementScript playerMovementScript;
    public InteractionManager interactionScript;
    [SerializeField] private UIManager UIManagerScript;
    private bool UIOverride = false;
    private bool NetworkOverride = false;
    public bool OverrideGetSet  // this will pause the game while menus are open
    {
        get
        {
            return UIOverride;
        }
        set
        {
            UIOverride = value;
            if(value == true)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
    }

# region Movement Inputs
    private InputAction moveAction;
    [Header ("Movement")]
    [SerializeField] private float moveSpeed = 0.01f; // base movement speed for the player
    [SerializeField] private NetworkObject playerObjectRef;   // reference to the player object
    [SerializeField] private Vector2 moveValue; // vector  movement value, shows direction player is moving (normalised)

    private InputAction shiftAction;    // checks if shift / sprint is being pressed
    [SerializeField] private float sprintSpeed = 2f;    // a scale factor for the player to increase while sprinting based on move speed

# endregion

# region InteractionInputs

    private InputAction leftMouse;  // left mouse click aciton
    private InputAction rightMouse; // right mouse click action
    private float LeftClickCount = 0;   // time the left click has been held for
    private float RightClickCount = 0;  // time the right click has been held for

    private InputAction scrollInput;
    [SerializeField] private float scrollValue;

    private InputAction InteractAction; // interact input action (E Key)
    private InputAction EscapeAction;   // Escape Input action (ESC Key)
    private InputAction InventoryAction;
    private InputAction dropInput;

# endregion

# region PointingDirection

    private InputAction lookAction;
    private InputAction MousePositionAction;
    [SerializeField] private Vector2 Mouseposition;
    [SerializeField] private Vector2 MouseDirection = Vector2.zero;
    [SerializeField] private Vector2 TrueLookdirection;
    private int UpdateCounter = 0;

# endregion
    
    void Start()
    {
        NetworkOverride = true;
    }

    void OnEnable() // when the input script is enabled
    {
        
        //InputAction.FindActionMap("Player");

        //this gets a reference to each of the actions in the player input map
        moveAction = InputSystem.actions.FindAction("Move");
        leftMouse = InputSystem.actions.FindAction("Primary");
        rightMouse = InputSystem.actions.FindAction("Secondary");
        shiftAction = InputSystem.actions.FindAction("Sprint");
        InteractAction = InputSystem.actions.FindAction("Interact");
        EscapeAction = InputSystem.actions.FindAction("Escape");
        lookAction = InputSystem.actions.FindAction("Look Direction");
        MousePositionAction = InputSystem.actions.FindAction("Mouse Position");
        InventoryAction = InputSystem.actions.FindAction("Inventory");
        scrollInput = InputSystem.actions.FindAction("Scroll");
        dropInput = InputSystem.actions.FindAction("Drop Item");

        if(UIManagerScript == null)
        {
            UIManagerScript = GameManager.Instance.UIManagerSingleton;
        }

        SetupPanels();
    }

    void SetupPanels()
    {
        UIManagerScript.SetUpPanel();
        OverrideGetSet = false;
    }

    private void Update()
    {
        if(NetworkOverride) return;
        
        InventoryToggle();

        if(OverrideGetSet == false) // inputs will be undetected if Override is active
        {
            CheckMisc();
            CheckLeftMouseInput();
            CheckRightMouseInput();
            UpdateModel();
        }
    }

    private void FixedUpdate()
    {
        if(NetworkOverride) return;

        if(OverrideGetSet == false) // inputs will be undetected if Override is active
        {
            CheckPhysMisc();
        }
        MousePointer();
    }

    private void UpdateModel()
    {
        interactionScript.MoveHitmarker_Rpc(TrueLookdirection);
    }
    
    private void InventoryToggle()
    {
        if(InventoryAction.WasPressedThisFrame())
        {
            UITabButton();
        }

        if(InteractAction.WasPressedThisFrame())    // checks interact button (E Key)
        {
            OverrideGetSet = interactionScript.InteractkeyMethod();
        }

        if(EscapeAction.WasPressedThisFrame())  // checks if Escape has been selected (ESC Key)
        {
            UIEscButton();
        }
    }

    private void CheckPhysMisc()
    {
        //Checks Movement values
        moveValue = moveAction.ReadValue<Vector2>();    // checks movement values for the player
        MovePlayer(moveValue);  // calls movement script
    }

    private void CheckMisc()    // checks any miscellanious inputs short enough for just 1 functions
    {

        if(dropInput.WasPressedThisFrame())  // checks if Escape has been selected (ESC Key)
        {
            interactionScript.DropheldObject();
            Debug.Log("Player clicked Q to Drop Item");
        }

        scrollValue = scrollInput.ReadValue<float>();

        if(scrollValue != 0)
        {
            //Debug.Log("Player scroll value is equal to: " + scrollValue);
            UIManagerScript.ScrollHotInventory(scrollValue);
        }
    }

    private void MousePointer()
    {
        if(UpdateCounter != 8)  // games slows due to too many updates, this slows the updates down.
        {
            UpdateCounter ++;
            return;
        }
        else
        {
            UpdateCounter = 0;
        }

        // this gets the direction based on the mouse position on the screen
        //Vector2 TempMouseVal = (lookAction.ReadValue<Vector2>() - new Vector2(Screen.width / 2f, Screen.height / 2f));

        // this gets the direction based on the mouse position in relation to the player character
        Vector2 TempMouseVal = (Camera.main.ScreenToWorldPoint(lookAction.ReadValue<Vector2>()) - interactionScript.gameObject.transform.position);
        
        if(MouseDirection != TempMouseVal) // gets players normalised mouse position
        {
            MouseDirection = TempMouseVal;

            TrueLookdirection = MouseDirection.normalized;
        }
    }
    

    private void CheckRightMouseInput() // checks different right mouse inputs
    {
        if(rightMouse.IsPressed())
        {
            RightClickCount ++;
            //Debug.Log("Left Mouse was pressed: current time is: " + LeftClickCount);
        }

        if(rightMouse.WasPressedThisFrame())
        {
            
            //Debug.Log("Right Mouse was pressed this frame");
        }

        if(rightMouse.WasReleasedThisFrame())
        {
            Debug.Log("Right Mouse was Released, mouse was held for: " + RightClickCount);
            RightClickCount = 0;
        }
    }

    private void CheckLeftMouseInput()  // checks different left mouse inputs
    {
        if(leftMouse.IsPressed())
        {
            LeftClickCount ++;
            //Debug.Log("Left Mouse was pressed: current time is: " + LeftClickCount);
        }

        if(leftMouse.WasPressedThisFrame())
        {
            interactionScript.LeftClick_Rpc();
           // Debug.Log("Left Mouse was pressed this frame");
        }

        if(leftMouse.WasReleasedThisFrame())
        {
            //Debug.Log("Left Mouse was Released, mouse was held for: " + LeftClickCount);
            LeftClickCount = 0;
        }
    }



    private void MovePlayer(Vector2 moveValue) // move to model and view class
    {
        //PlayerObject.transform.position += (Vector3)(moveValue * CheckSprint() * 0.01f );
        playerMovementScript.MovePlayer_Rpc(moveValue, CheckSprint());
        playerMovementScript.MovePlayer(moveValue, CheckSprint());
        

        if(moveValue != Vector2.zero)
        {
            TrueLookdirection = moveValue;
        }
    }

    private float CheckSprint() // checks if the sprint key is pressed, and returns an appropriate value to the movement function
    {
        if(shiftAction.IsPressed())
        {
            Debug.Log("Player is Sprinting");
            return sprintSpeed * moveSpeed;
        }
        
        return moveSpeed;
        
    }

    public void UITabButton()
    {
        OverrideGetSet = UIManagerScript.InventoryinputButton();
    }

    public void UIEscButton()
    {
        OverrideGetSet = UIManagerScript.OpenEscMenu();
    }

    public void SetUpPlayerObject(NetworkObject playerObject)
    {
        playerObjectRef = playerObject;
        playerMovementScript = playerObject.GetComponent<PlayerMovementScript>();
        interactionScript = playerObject.GetComponent<InteractionManager>();
        NetworkOverride = false;
        Debug.Log("Input managerController references for player have been assigned");
    }

}
