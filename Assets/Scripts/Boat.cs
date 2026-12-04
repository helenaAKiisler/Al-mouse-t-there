using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class Boat : MonoBehaviour
{
    public bool PlayerMounted = false;
    private PlayerMovement playerMovement;
    private Animator playerAnimator;
    private Rigidbody boatRigidbody;
    private Vector2 movementInput;
    public float moveSpeed = 5f;
    public float rotationSpeed = 0.5f;
    public Transform playerTransform;
    private GameObject playerObject;
    
    [SerializeField] public Transform playerSlot;
    [SerializeField] public Transform npcSlot;
    private PlayerInput boatInput;
    public GameObject boatObject;
    public  Transform boatTransform;
    public Transform waterPlaneLevel;
    public GameObject player;

    public bool NPCOnBoat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boatRigidbody =  GetComponent<Rigidbody>();
        boatInput = GetComponent<PlayerInput>();
        boatObject = gameObject;
        boatTransform = boatObject.transform;
        
        boatInput.enabled = false;
        MountBoat(player);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void FixedUpdate()
    {
        Vector3 pos = boatRigidbody.position;

        // if (WaterLevels.Instance != null)
        // {
        //     pos.y = WaterLevels.Instance.transform.position.y;
        // } else if (waterPlaneLevel != null)
        // {
        //     pos.y = waterPlaneLevel.position.y;
        // }

        boatRigidbody.MovePosition(pos); //resets position to the water y-level
        
        if (!PlayerMounted)
        {
            if (boatObject.GetComponentInParent<ObjectDockable>() != null)
            {
                //Boat's position gets set to dockable object's transform - doesnt move with waterlevel
                boatRigidbody.position = boatObject.GetComponentInParent<ObjectDockable>().GetBoatLocation().position;
            }
            return;
        }
        
        //Calculating movement direction
        Vector3 myMove = new Vector3(movementInput.x, 0f,
            movementInput.y);

        //When moving...
        //Checking movementInput since that's  what gets updated by input system
        if (movementInput != Vector2.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(myMove);
            //Separate rotation and movement
            //using slerp for smoothly rotating towards target location
            boatRigidbody.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * moveSpeed * rotationSpeed));
            boatRigidbody.MovePosition(transform.position + myMove * (Time.fixedDeltaTime * moveSpeed));
            
        }
        playerTransform.localPosition = Vector3.zero;
        playerTransform.localRotation = Quaternion.identity;
        print("still locking player");
    }

    void OnDrive(InputValue value)
    {
        //WASD
        movementInput = value.Get<Vector2>();
        // Debug.Log("Movement input: " + movementInput);
    }

    void moveBoat(Vector3 direction)
    {
        boatRigidbody.linearVelocity = direction * moveSpeed * Time.fixedDeltaTime;
    }

    public void MountBoat(GameObject player)
    {
        // Get the player's components
        playerObject = player;
        playerMovement = player.GetComponent<PlayerMovement>();
        playerAnimator = player.GetComponentInChildren<Animator>();
        playerTransform = player.transform;

        if (playerMovement == null)
        {
            Debug.LogError("PlayerMovement component not found on player!");
            return;
        }

        // Disable normal player movement
        //playerMovement.enabled = false;
        playerMovement.isInBoat = true;
        //Also the animation
        playerAnimator.SetFloat("Speed", 0);


        // Attach player to the boat
        playerTransform.SetParent(playerSlot, false);
        playerTransform.localPosition = Vector3.zero;
        playerTransform.localRotation = Quaternion.identity;
        
        //Disabling player's playerInput
        PlayerInput playerInput = player.GetComponent<PlayerInput>();

        if (playerInput != null)
        {
            playerInput.enabled = false;
        }

        boatInput.enabled = true;
        
        // Enable boat movement
        PlayerMounted = true;

        print("Player Mounted: " + PlayerMounted);
    }

    public void OnMount(InputValue value)
    {
        PlayerBoatInteraction PBI = playerObject.GetComponent<PlayerBoatInteraction>();
        print("dismounting");
        if (!(PBI.seesDock))
        {
            return;
        }
        PBI.dock.Dock(boatObject);
        DisMountBoat(PBI);
        
    }

    public void MountNPC(GameObject NPC)
    {
        if (NPC != null)
        {
            //Disable npc-movement
            NPCMovement npcMoveInput = NPC.GetComponent<NPCMovement>();
            NavMeshAgent navAgent = NPC.GetComponent<NavMeshAgent>();
            //SafetyCheck
            if (npcMoveInput != null)
            {
                npcMoveInput.enabled = false;
            }
            if (navAgent != null)
            {
                navAgent.enabled = false;
            }

            //Attach NPC to boat
            Transform npcTransform = NPC.transform;
            if (npcSlot != null)
            {
                //Disabling colliders to fix boat sinking
                    // NPC.GetComponent<NavMeshAgent>().enabled = false;
                    NPC.GetComponent<CapsuleCollider>().enabled = false;
                
                npcTransform.SetParent(npcSlot, false);
                npcTransform.localPosition = Vector3.zero;
                npcTransform.localRotation = Quaternion.identity;
                
                NPCOnBoat = true;
                Debug.Log("NPC Mounted!!");
            }
            
        }
    }
    
    public void DisMountBoat(PlayerBoatInteraction PBI)
    {
        playerMovement = playerObject.GetComponent<PlayerMovement>();
        playerTransform = playerObject.transform;
        //playerObject = player;
        
        boatInput.enabled = false;
        playerMovement.isInBoat = false;
        
        playerTransform.SetParent(null, false);
        playerTransform.position = PBI.dock.playerLocation.position;
        playerTransform.rotation = Quaternion.identity;
        
        PlayerInput playerInput = playerObject.GetComponent<PlayerInput>();
        
        playerInput.enabled = true;
        playerMovement.enabled = true;
        
        PlayerMounted = false;
    }
}
