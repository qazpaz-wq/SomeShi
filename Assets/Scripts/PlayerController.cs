using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System;

public class PlayerController : MonoBehaviour
{
    
    [SerializeField] private InputActionAsset PlayerControls;
    [SerializeField] private RectTransform CenterDot;
    [SerializeField] private GameObject Camera, PauseMenu, SensSlider;
    [SerializeField] private int CurrentItem;
    [SerializeField] public int CurrentItemID;
    [SerializeField] public int[] QuickInventory = new int[9];
    [SerializeField] private ItemBarController ItemBarController;
    [SerializeField] private GameObject item;
    [SerializeField] private Sprite[] Icons;

    private InputAction moveI, jumpI, interactI, viewI, pauseI, sprintI, itemChangeI;

    private Animator dotAnim, PlayerAnim;

    private Rigidbody rb;
    
    private Interactable currentInteractable;
    private Vector2 moveDir, mouseDelta;

    private float pitch, yaw, isJump, isSprint, MoveSpeed, isInteract;
    private bool isGround, haveInter;
    public bool isPaused;

    [Range(0, 3000)]
    [SerializeField] private float WalkSpeed;

    [Range(0, 3000)]
    [SerializeField] private float SprintSpeed; 
    
    [Range(10, 100)]
    [SerializeField] private float JumpForce;
    
    [Range(0, 1000)]
    [SerializeField] private float MouseSens;

    [Range(50, 90)] 
    [SerializeField] private float maxPitch;

    [Range(0.1f, 2f)] 
    [SerializeField] private float interactionDistance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {

        moveI = PlayerControls.FindActionMap("Player").FindAction("Move");
        jumpI = PlayerControls.FindActionMap("Player").FindAction("Jump");
        viewI = PlayerControls.FindActionMap("Player").FindAction("Look");
        pauseI = PlayerControls.FindActionMap("Player").FindAction("Pause");
        sprintI = PlayerControls.FindActionMap("Player").FindAction("Sprint");
        itemChangeI = PlayerControls.FindActionMap("Player").FindAction("ItemChange");
        interactI = PlayerControls.FindActionMap("Player").FindAction("Interact");
        
        rb = GetComponent<Rigidbody>();
        PlayerAnim = GetComponent<Animator>();

        yaw = transform.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        dotAnim = CenterDot.gameObject.GetComponent<Animator>();

        OnItemChange(new InputAction.CallbackContext());

    } 

    void OnEnable()
    {
        PlayerControls.FindActionMap("Player").Enable();

        itemChangeI.performed += OnItemChange;
        pauseI.performed += OnPause;
        interactI.performed += OnInteract;
        jumpI.performed += OnJump;

    }

    void OnDisable()
    {
        itemChangeI.performed -= OnItemChange;
        pauseI.performed -= OnPause;
        interactI.performed -= OnInteract;
        jumpI.performed -= OnJump;
        PlayerAnim.SetBool("isWalk", false);


        PlayerControls.FindActionMap("Player").Disable();
    }

    // Update is called once per frame
    void Update()
    {
      
        if (isPaused) return;
        LoadInputs();
        HandleLook();
        LogEverything();

    }

    void FixedUpdate()
    {

        if (isPaused) return;
        CheckInteractions();
        Movement();
        
    }

    private void LoadInputs()
    {

        if (isPaused) return;
        mouseDelta = viewI.ReadValue<Vector2>();
        moveDir = moveI.ReadValue<Vector2>();
        isSprint = sprintI.ReadValue<float>();
        isInteract = interactI.ReadValue<float>();

    }

    private void Movement()
    {
        switch (isSprint)
        {
            case 0:
                MoveSpeed = WalkSpeed;
                break;

            case 1:
                MoveSpeed = SprintSpeed;
                break;

        }
        
        Vector3 Move = ((transform.forward * moveDir.y * MoveSpeed) + (transform.right * moveDir.x * MoveSpeed)) * Time.deltaTime;
        rb.linearVelocity = new Vector3(Move.x, rb.linearVelocity.y, Move.z);

        if(Mathf.Max(moveDir.x, moveDir.y) != 0) PlayerAnim.SetBool("isWalk", true);
        else PlayerAnim.SetBool("isWalk", false);
        
        PlayerAnim.SetFloat("WalkSpeed", Mathf.Max(Mathf.Max(moveDir.x, moveDir.y) * (isSprint + 1f), 1));

    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (isPaused) return;
        if (isGround) {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(0f, JumpForce, 0f, ForceMode.Impulse);
        }

    }

    private void HandleLook()
    {
        yaw += mouseDelta.x * MouseSens;
        pitch = Mathf.Clamp(pitch - mouseDelta.y * MouseSens, -maxPitch, maxPitch);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        Camera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

    }

    private void CheckInteractions()
    {
        if (isPaused) return;
        RaycastHit hit;
        Ray ray = Camera.GetComponent<Camera>().ScreenPointToRay(CenterDot.position);
        
        if (Physics.Raycast(ray, out hit, interactionDistance) && hit.collider.gameObject.GetComponent<Interactable>() != null) {
            haveInter = true;
            currentInteractable = hit.collider.gameObject.GetComponent<Interactable>();
            //CenterDot.GetComponent<Image>().color = new Color(0, 255, 0, 0.6f);
            dotAnim.SetBool("isUp", true);
        }
        else {
            haveInter = false;
            currentInteractable = null;
            //CenterDot.GetComponent<Image>().color = new Color(255, 255, 255, 0.6f);
            dotAnim.SetBool("isUp", false);
        }

    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (isPaused || currentInteractable == null) return;

        //if (currentInteractable.gameObject.GetComponent<Dialogues>() != null)
          //  Camera.transform.LookAt(currentInteractable.gameObject.transform);

        currentInteractable.interaction();
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        isPaused = !isPaused;
        PauseMenu.SetActive(isPaused);

        if (isPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;
            MouseSens = 2 * SensSlider.GetComponent<Slider>().value;
        }
    }

    private void LogEverything()
    {

        //Debug.Log($"Move = ({Mathf.Round(moveDir.x * 10f) * 0.1f}, {Mathf.Round(moveDir.y * 10f) * 0.1f}) isGround = ({isGround}) Mouse = ({Mathf.Round(mouseDelta.x * 10f) * 0.1f}, {Mathf.Round(mouseDelta.y * 10f) * 0.1f}) AI = ({haveInter}) currentInt = ({currentInteractable}) I = ({isInteract})");
    
    }

    private void OnItemChange(InputAction.CallbackContext context)
    {
        if (isPaused) context = new InputAction.CallbackContext();

        float direction = context.ReadValue<float>();
        CurrentItem += (int)direction;

        CurrentItem = (CurrentItem + QuickInventory.Length) % QuickInventory.Length;

        CurrentItemID = QuickInventory[CurrentItem];

        ItemBarController.UpdateBar(QuickInventory, CurrentItem);

        item.GetComponent<SpriteRenderer>().sprite = Icons[CurrentItemID];
    }
    
    public void AddItem(int ItemID)
    {
        CurrentItem = Array.IndexOf(QuickInventory, 0);
        QuickInventory[Array.IndexOf(QuickInventory, 0)] = ItemID;
        OnItemChange(new InputAction.CallbackContext());
    }

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.tag == "Ground") isGround = true;
    }
    private void OnCollisionExit(Collision col){
        if (col.gameObject.tag == "Ground") isGround = false;
    }

}
