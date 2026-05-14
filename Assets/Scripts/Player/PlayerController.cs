using UnityEngine;
using Mirror;
using HappyIsland.Core;

namespace HappyIsland.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : NetworkBehaviour
    {
        [Header("Movement")]
        public float walkSpeed = 5f;
        public float runSpeed = 8f;
        public float rotationSpeed = 10f;
        public float gravity = -9.81f;

        [Header("Mobile Controls")]
        public float joystickSensitivity = 1f;
        public float deadZone = 0.1f;

        private CharacterController characterController;
        private Vector3 velocity;
        private bool isGrounded;

        // Mobile joystick input
        private Vector2 moveInput;
        private Vector2 lookInput;

        [Header("Interaction")]
        public float interactDistance = 3f;
        public LayerMask interactableLayers;

        [Header("Animation")]
        public Animator animator;

        void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();
            
            // Enable camera for local player
            Camera.main?.GetComponent<CameraFollow>()?.SetTarget(transform);
            
            // Setup mobile controls
            SetupMobileControls();
        }

        void SetupMobileControls()
        {
            // This will be connected to UI joystick
            var joystick = FindObjectOfType<UI.VirtualJoystick>();
            if (joystick != null)
            {
                joystick.OnJoystickInput += OnJoystickInput;
            }
        }

        void OnJoystickInput(Vector2 input)
        {
            moveInput = input;
        }

        void Update()
        {
            if (!isLocalPlayer) return;

            HandleMovement();
            HandleRotation();
            HandleInteraction();
            HandleAnimation();
        }

        void HandleMovement()
        {
            isGrounded = characterController.isGrounded;
            
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }

            // Get input from joystick or keyboard
            float horizontal = moveInput.x;
            float vertical = moveInput.y;

            // Keyboard fallback
            if (horizontal == 0 && vertical == 0)
            {
                horizontal = Input.GetAxis("Horizontal");
                vertical = Input.GetAxis("Vertical");
            }

            // Apply deadzone
            if (Mathf.Abs(horizontal) < deadZone) horizontal = 0;
            if (Mathf.Abs(vertical) < deadZone) vertical = 0;

            Vector3 move = new Vector3(horizontal, 0, vertical).normalized;
            
            float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            
            if (move.magnitude > 0.1f)
            {
                characterController.Move(move * speed * Time.deltaTime);
            }

            // Gravity
            velocity.y += gravity * Time.deltaTime;
            characterController.Move(velocity * Time.deltaTime);

            // Sync to server
            if (isClient)
            {
                CmdUpdatePosition(transform.position, transform.rotation);
            }
        }

        void HandleRotation()
        {
            // For mobile: rotate towards movement direction
            // For desktop: mouse look or arrow keys
            
            Vector3 moveDir = new Vector3(moveInput.x, 0, moveInput.y);
            if (moveDir.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        void HandleInteraction()
        {
            if (Input.GetButtonDown("Fire1") || Input.GetMouseButtonDown(0))
            {
                // Raycast forward
                Ray ray = new Ray(transform.position + Vector3.up, transform.forward);
                if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableLayers))
                {
                    var gatherable = hit.collider.GetComponent<World.Gatherable>();
                    if (gatherable != null)
                    {
                        CmdGather(gatherable.netId);
                    }

                    var craftingStation = hit.collider.GetComponent<Crafting.CraftingStation>();
                    if (craftingStation != null)
                    {
                        craftingStation.OpenUI();
                    }
                }
            }
        }

        void HandleAnimation()
        {
            if (animator == null) return;

            bool isMoving = moveInput.magnitude > deadZone;
            animator.SetBool("IsMoving", isMoving);
            animator.SetBool("IsRunning", Input.GetKey(KeyCode.LeftShift) && isMoving);
            animator.SetFloat("Speed", moveInput.magnitude);
        }

        [Command]
        void CmdUpdatePosition(Vector3 position, Quaternion rotation)
        {
            // Server-side validation here
            RpcSyncPosition(position, rotation);
        }

        [ClientRpc(includeOwner = false)]
        void RpcSyncPosition(Vector3 position, Quaternion rotation)
        {
            if (isLocalPlayer) return;
            
            // Smooth interpolation for remote players
            transform.position = Vector3.Lerp(transform.position, position, 0.1f);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 0.1f);
        }

        [Command]
        void CmdGather(uint targetNetId)
        {
            if (!NetworkServer.spawned.TryGetValue(targetNetId, out NetworkIdentity identity))
                return;

            var gatherable = identity.GetComponent<World.Gatherable>();
            if (gatherable == null) return;

            // Check distance
            float distance = Vector3.Distance(transform.position, gatherable.transform.position);
            if (distance > interactDistance * 1.5f) return;

            // Get player inventory
            var inventory = GetComponent<Inventory>();
            if (inventory == null) return;

            // Calculate yield with tool bonuses
            int yield = gatherable.baseYield;
            
            // Check equipped tool
            var equippedTool = GetEquippedTool();
            if (equippedTool != null && equippedTool.toolType == gatherable.requiredToolType)
            {
                yield += equippedTool.toolPower;
            }

            // Give resources
            inventory.AddItem(gatherable.resourceItemID, yield);

            // Damage the resource node
            gatherable.Gather();

            // Damage tool
            if (equippedTool != null)
            {
                GetComponent<Inventory>().UseItem(GetComponent<Inventory>().selectedHotbarSlot);
            }
        }

        Core.Item GetEquippedTool()
        {
            var inventory = GetComponent<Inventory>();
            if (inventory == null) return null;

            int slot = inventory.selectedHotbarSlot;
            if (slot < inventory.Slots.Count)
            {
                var slotData = inventory.Slots[slot];
                if (!slotData.IsEmpty)
                {
                    return ItemDatabase.Instance?.GetItem(slotData.itemID);
                }
            }
            return null;
        }
    }
}
