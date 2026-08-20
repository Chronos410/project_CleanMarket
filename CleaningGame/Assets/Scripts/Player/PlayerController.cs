using UnityEngine;

namespace CleanMarket.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5.0f;
        [SerializeField] private float sprintMultiplier = 1.5f;
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -19.62f;
        [SerializeField] private float airControlMultiplier = 0.85f;

        [Header("Jump QoL Settings")]
        [SerializeField] private float coyoteTime = 0.15f;
        [SerializeField] private float jumpBufferTime = 0.15f;

        [Header("Crouch Settings")]
        [SerializeField] private float crouchSpeedMultiplier = 0.5f;
        [SerializeField] private float standingHeight = 1.8f;
        [SerializeField] private float crouchingHeight = 0.9f;
        [SerializeField] private float standingCameraY = 1.6f;
        [SerializeField] private float crouchingCameraY = 0.8f;
        [SerializeField] private float crouchTransitionSpeed = 12.0f;

        [Header("Look Settings")]
        [SerializeField] private Transform cameraHolder;
        [SerializeField] private float mouseSensitivity = 2.0f;
        [SerializeField] private float minPitch = -85.0f;
        [SerializeField] private float maxPitch = 85.0f;
        [SerializeField] private bool smoothLook = false;
        [SerializeField] private float lookSmoothing = 30.0f;

        // Internal State
        private CharacterController characterController;
        private Vector3 velocity;
        private float xRotation = 0f;
        private bool isGrounded;
        private bool isCrouching = false;
        private bool isInputLocked = false;

        // QoL Timers
        private float coyoteTimeCounter;
        private float jumpBufferCounter;

        public float MouseSensitivity
        {
            get => mouseSensitivity;
            set
            {
                mouseSensitivity = Mathf.Clamp(value, 0.1f, 10.0f);
                PlayerPrefs.SetFloat("MouseSensitivity", mouseSensitivity);
                PlayerPrefs.Save();
            }
        }

        public bool IsInputLocked => isInputLocked;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // Set Player Layer to 8 and ignore physics collisions with Item Layer 9
            gameObject.layer = 8;
            Physics.IgnoreLayerCollision(8, 9, true);

            characterController = GetComponent<CharacterController>();
            if (characterController == null)
            {
                characterController = gameObject.AddComponent<CharacterController>();
            }

            // Setup Camera Holder if missing and ensure single active Player Camera
            if (cameraHolder == null)
            {
                Camera childCam = GetComponentInChildren<Camera>();
                if (childCam != null)
                {
                    cameraHolder = childCam.transform;
                }
                else
                {
                    Camera sceneCam = Camera.main;
                    if (sceneCam == null)
                    {
                        Camera[] allCams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
                        if (allCams.Length > 0) sceneCam = allCams[0];
                    }

                    if (sceneCam != null)
                    {
                        sceneCam.transform.SetParent(transform, false);
                        sceneCam.transform.localPosition = new Vector3(0f, standingCameraY, 0f);
                        sceneCam.transform.localRotation = Quaternion.identity;
                        sceneCam.tag = "MainCamera";
                        cameraHolder = sceneCam.transform;
                    }
                    else
                    {
                        GameObject camObj = new GameObject("Main Camera");
                        camObj.transform.SetParent(transform, false);
                        camObj.transform.localPosition = new Vector3(0f, standingCameraY, 0f);
                        camObj.transform.localRotation = Quaternion.identity;
                        Camera cam = camObj.AddComponent<Camera>();
                        cam.tag = "MainCamera";
                        cameraHolder = camObj.transform;
                    }
                }
            }

            // Disable any extra/secondary cameras in the scene so ONLY the player camera is active!
            Camera[] remainingCams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            foreach (var c in remainingCams)
            {
                if (c != null && c.transform != cameraHolder && !c.transform.IsChildOf(cameraHolder))
                {
                    c.gameObject.SetActive(false);
                }
            }
        }

        private void Start()
        {
            SetInputLock(false);
            mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2.0f);
            CleanMarket.UI.UIFontHelper.EnsureEventSystemExists();
            CleanMarket.UI.PauseSettingsUI.EnsureInstanceExists();
            CleanMarket.UI.UpgradeUI.EnsureInstanceExists();

            if (cameraHolder != null)
            {
                xRotation = cameraHolder.localEulerAngles.x;
                if (xRotation > 180f) xRotation -= 360f;
            }
        }

        private void Update()
        {
            // Toggle menu or close sub-menus on ESC key press
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (CleanMarket.UI.UpgradeUI.Instance != null && CleanMarket.UI.UpgradeUI.Instance.IsOpen)
                {
                    CleanMarket.UI.UpgradeUI.Instance.CloseUI();
                    return;
                }

                if (CleanMarket.UI.PauseSettingsUI.Instance != null)
                {
                    CleanMarket.UI.PauseSettingsUI.Instance.ToggleUI();
                }
            }

            if (isInputLocked) return;

            HandleMouseLook();
            HandleMovement();
        }

        private void HandleMouseLook()
        {
            // Direct 1:1 instant mouse look
            float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

            if (smoothLook)
            {
                xRotation -= mouseY;
                xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);
                Quaternion targetCamRot = Quaternion.Euler(xRotation, 0f, 0f);
                cameraHolder.localRotation = Quaternion.Slerp(cameraHolder.localRotation, targetCamRot, Time.deltaTime * lookSmoothing);
                transform.Rotate(Vector3.up * mouseX);
            }
            else
            {
                xRotation -= mouseY;
                xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

                cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
                transform.Rotate(Vector3.up * mouseX);
            }
        }

        private void HandleMovement()
        {
            bool wasGroundedBefore = isGrounded;
            isGrounded = characterController.isGrounded;

            // 1. Coyote Time logic & Landing Detection
            if (isGrounded)
            {
                coyoteTimeCounter = coyoteTime;
                if (velocity.y < 0)
                {
                    velocity.y = -2f; // Downward force to stay grounded
                }

                if (!wasGroundedBefore)
                {
                    CleanMarket.Audio.AudioManager.EnsureInstanceExists();
                    CleanMarket.Audio.AudioManager.Instance?.PlayJumpLanding();
                }
            }
            else
            {
                coyoteTimeCounter -= Time.deltaTime;
            }

            // 2. Jump Buffer logic
            if (Input.GetButtonDown("Jump"))
            {
                jumpBufferCounter = jumpBufferTime;
            }
            else
            {
                jumpBufferCounter -= Time.deltaTime;
            }

            // Crouch input & Height / Camera Transition
            isCrouching = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

            float targetHeight = isCrouching ? crouchingHeight : standingHeight;
            float targetCamY = isCrouching ? crouchingCameraY : standingCameraY;

            characterController.height = Mathf.Lerp(characterController.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);
            characterController.center = new Vector3(0f, characterController.height * 0.5f, 0f);

            if (cameraHolder != null)
            {
                Vector3 camLocalPos = cameraHolder.localPosition;
                camLocalPos.y = Mathf.Lerp(camLocalPos.y, targetCamY, Time.deltaTime * crouchTransitionSpeed);
                cameraHolder.localPosition = camLocalPos;
            }

            // Movement Inputs & Speed
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            Vector3 moveInput = (transform.right * horizontal + transform.forward * vertical).normalized;
            float currentSpeed = isCrouching ? (moveSpeed * crouchSpeedMultiplier) : (Input.GetKey(KeyCode.LeftShift) ? (moveSpeed * sprintMultiplier) : moveSpeed);

            // Move with ground crispness / air control
            float speedFactor = isGrounded ? 1.0f : airControlMultiplier;
            characterController.Move(moveInput * (currentSpeed * speedFactor) * Time.deltaTime);

            // Trigger Walking Sound
            bool isWalking = isGrounded && moveInput.sqrMagnitude > 0.01f;
            CleanMarket.Audio.AudioManager.EnsureInstanceExists();
            CleanMarket.Audio.AudioManager.Instance?.SetWalking(isWalking);

            // 3. Trigger Jump via Coyote Time & Jump Buffer
            if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumpBufferCounter = 0f; // Consume buffer
                coyoteTimeCounter = 0f;  // Consume coyote time

                CleanMarket.Audio.AudioManager.EnsureInstanceExists();
                CleanMarket.Audio.AudioManager.Instance?.PlayJump();
            }

            // 4. Variable Jump Height (Short Hop)
            if (Input.GetButtonUp("Jump") && velocity.y > 0f)
            {
                velocity.y *= 0.5f;
            }

            // Gravity
            velocity.y += gravity * Time.deltaTime;
            characterController.Move(Vector3.up * velocity.y * Time.deltaTime);
        }

        public void SetInputLock(bool isLocked)
        {
            isInputLocked = isLocked;

            if (isLocked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}

