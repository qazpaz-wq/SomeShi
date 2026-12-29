using UnityEngine;

public class DialogueWindowController : MonoBehaviour
{

    private void OnEnable()
    {

        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    public void Begin(Dialogues.Dialogue info)
    {
        
    }
}
