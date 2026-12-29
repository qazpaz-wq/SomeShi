using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    
    [SerializeField] private InputActionAsset PlayerControls;
    [SerializeField] private RectTransform CenterDot;
    [SerializeField] private GameObject Camera;
    [SerializeField] private GameObject PauseMenu;
    [SerializeField] private GameObject SensSlider;

    private InputAction moveI;
    private InputAction jumpI;
    private InputAction interactI;
    private InputAction viewI;
    private InputAction pauseI;
    private InputAction sprintI;

    private Animator dotAnim;
    private Animator PlayerAnim;

    private Rigidbody rb;
    
    private Interactable currentInteractable;
    private Vector2 moveDir;
    private Vector2 mouseDelta;
    private float pitch;
    private float yaw;
    private float isJump;
    private float isInter;
    private float isPause;
    private float isSprint;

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

    private bool isGround;
    private bool haveInter;
    private bool interactedThisClick;
    private bool pauseThisClick;
    private bool isPaused;
    

    private float MoveSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveI = PlayerControls.FindActionMap("Player").FindAction("Move");
        jumpI = PlayerControls.FindActionMap("Player").FindAction("Jump");
        viewI = PlayerControls.FindActionMap("Player").FindAction("Look");
        pauseI = PlayerControls.FindActionMap("Player").FindAction("Pause");
        sprintI = PlayerControls.FindActionMap("Player").FindAction("Sprint");

        interactI = PlayerControls.FindActionMap("Player").FindAction("Interact");
        rb = GetComponent<Rigidbody>();
        PlayerAnim = GetComponent<Animator>();

        yaw = transform.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        dotAnim = CenterDot.gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        LoadInputs();

        Pause();

        if (!isPaused){

            CheckInteractions();
            Interact();
        
            HandleLook();

        }

        LogEverything();
        
    }

    void FixedUpdate()
    {
        
        Movement();
        HandleJumping();

    }

    private void LoadInputs()
    {
        
        mouseDelta = viewI.ReadValue<Vector2>();
        moveDir = moveI.ReadValue<Vector2>();
        isJump = jumpI.ReadValue<float>();
        isInter = interactI.ReadValue<float>();
        isPause = pauseI.ReadValue<float>();
        isSprint = sprintI.ReadValue<float>();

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

    private void HandleJumping()
    {
        
        if (isJump == 1 && isGround) {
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

    private void Interact()
    {
        
        if (haveInter && isInter == 1f){
            if(!interactedThisClick) {
                currentInteractable.interaction();
                interactedThisClick = true;
            }
        }
        else interactedThisClick = false;
        
    }

    private void Pause()
    {
        if(isPause == 1f) {

            if(!pauseThisClick){

                isPaused = !isPaused;
                pauseThisClick = true;
                PauseMenu.SetActive(isPaused);
                switch (isPaused)
                {

                    case true:
                        Cursor.lockState = CursorLockMode.None;
                        Cursor.visible = true;
                        Time.timeScale = 0f;
                        break;

                    case false:
                        Cursor.lockState = CursorLockMode.Locked;
                        Cursor.visible = false;
                        Time.timeScale = 1f;
                        MouseSens = 2 * SensSlider.GetComponent<Slider>().value;
                        break;

                }

            }

        }

        else pauseThisClick = false;
    }

    private void LogEverything()
    {

        Debug.Log($"Move = ({Mathf.Round(moveDir.x * 10f) * 0.1f}, {Mathf.Round(moveDir.y * 10f) * 0.1f}) Jump = ({isJump}) Interact = ({isInter}) isGround = ({isGround}) Mouse = ({Mathf.Round(mouseDelta.x * 10f) * 0.1f}, {Mathf.Round(mouseDelta.y * 10f) * 0.1f}) AI = ({haveInter}) currentInt = ({currentInteractable})");
    
    }
    
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.tag == "Ground") isGround = true;
    }
    private void OnCollisionExit(Collision col){
        if (col.gameObject.tag == "Ground") isGround = false;
    }

}
