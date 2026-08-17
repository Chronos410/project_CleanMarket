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

        [Header("Look Settings")]
        [SerializeField] private Transform cameraHolder;
        [SerializeField] private float mouseSensitivity = 2.0f;
        [SerializeField] private float minPitch = -85.0f;
        [SerializeField] private float maxPitch = 85.0f;
        [SerializeField] private bool smoothLook = false; // Disabled by default for instant crisp look
        [SerializeField] private float lookSmoothing = 30.0f;

        // Internal State
        private CharacterController characterController;
        private Vector3 velocity;
        private float xRotation = 0f;
        private bool isGrounded;
        private bool isInputLocked = false;

        public float MouseSensitivity
        {
            get => mouseSensitivity;
            set => mouseSensitivity = Mathf.Clamp(value, 0.1f, 10.0f);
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

            characterController = GetComponent<CharacterController>();

            if (cameraHolder == null)
            {
                Camera mainCam = GetComponentInChildren<Camera>();
                if (mainCam != null)
                {
                    cameraHolder = mainCam.transform;
                }
                else
                {
                    GameObject camObj = new GameObject("PlayerCamera");
                    camObj.transform.SetParent(transform);
                    camObj.transform.localPosition = new Vector3(0, 1.6f, 0);
                    camObj.transform.localRotation = Quaternion.identity;
                    Camera cam = camObj.AddComponent<Camera>();
                    cam.tag = "MainCamera";
                    cameraHolder = camObj.transform;
                }
            }
        }

        private void Start()
        {
            SetInputLock(false);
            xRotation = cameraHolder.localEulerAngles.x;
            if (xRotation > 180f) xRotation -= 360f;
        }

        private void Update()
        {
            // Toggle menu on ESC key press
            if (Input.GetKeyDown(KeyCode.Escape))
            {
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
            // Raw mouse input for instant 1:1 response without latency or floatiness
            float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

            if (smoothLook)
            {
                // Optional smooth look mode
                xRotation -= mouseY;
                xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);
                Quaternion targetCamRot = Quaternion.Euler(xRotation, 0f, 0f);
                cameraHolder.localRotation = Quaternion.Slerp(cameraHolder.localRotation, targetCamRot, Time.deltaTime * lookSmoothing);
                transform.Rotate(Vector3.up * mouseX);
            }
            else
            {
                // Direct instant mouse look
                xRotation -= mouseY;
                xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

                cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
                transform.Rotate(Vector3.up * mouseX);
            }
        }

        private void HandleMovement()
        {
            isGrounded = characterController.isGrounded;
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f; // Downward force to keep grounded cleanly
            }

            // GetAxisRaw guarantees immediate acceleration and immediate stop when keys are released
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            Vector3 move = (transform.right * horizontal + transform.forward * vertical).normalized;

            float currentSpeed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? sprintMultiplier : 1.0f);
            
            // Move horizontally
            characterController.Move(move * currentSpeed * Time.deltaTime);

            // Jumping
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            // Gravity
            velocity.y += gravity * Time.deltaTime;
            characterController.Move(Vector3.up * velocity.y * Time.deltaTime);
        }

        public void SetInputLock(bool isLocked)
        {
            isInputLocked = isLocked;
            velocity = Vector3.zero; // Reset horizontal & vertical velocity instantly on lock change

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

