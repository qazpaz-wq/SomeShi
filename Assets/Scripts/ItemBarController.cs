using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class ItemBarController : MonoBehaviour
{
    [SerializeField] private Image[] items = new Image[9];
    [SerializeField] private Sprite[] Icons;
    [SerializeField] private InputActionReference ChangeItemI;
    private Animator anim;
    [SerializeField] private float delay = 1.5f;
    private Coroutine waitCoroutine;
    private bool isOpen;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void OnEnable()
    {
    
        ChangeItemI.action.started += inputStart;
        ChangeItemI.action.canceled += inputEnd;
    
    }

    void OnDisable()
    {
    
        ChangeItemI.action.started -= inputStart;
        ChangeItemI.action.canceled -= inputEnd;
    
    }

    public void UpdateBar(int[] IDs, int ItemOffset)
    {

        for(int i = 0; i < items.Length; i++)
        {

            int ItemPath = i - ItemOffset + 4;

            ItemPath = (ItemPath + items.Length) % items.Length;

            items[ItemPath].sprite = Icons[IDs[i]];

        }

    }

    private IEnumerator WaitAndChange()
    {
        yield return new WaitForSeconds(delay);
        isOpen = false;
        anim.SetBool("isOpen", isOpen); 
        waitCoroutine = null;
    }

    private void inputStart(InputAction.CallbackContext context)
    {
        isOpen = true;
        anim.SetBool("isOpen", isOpen);
    }

    private void inputEnd(InputAction.CallbackContext context)
    {
        if (waitCoroutine != null)
        {
            StopCoroutine(waitCoroutine);
        }
        

        waitCoroutine = StartCoroutine(WaitAndChange());
    }
}
