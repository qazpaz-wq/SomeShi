using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private string Action;
    [SerializeField] private Material[] colors;
    private int currColor;

    public void interaction(){
        switch (Action)
        {
            case "Destroy":
                Destroy(this.gameObject);
                break;

            case "ChangeColor":
                changeColor();
                break;

            case "Dialogue":
                GetComponent<Dialogues>().StartDialogue();
                break;

        }
        
    }

    private void changeColor()
    {

        currColor += 1;

        if (currColor >= colors.Length) currColor = 0;

        gameObject.GetComponent<MeshRenderer>().material = colors[currColor];

    }

}
