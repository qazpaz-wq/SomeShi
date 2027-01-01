using UnityEngine;
using TMPro;
using System;

public class DialogueWindowController : MonoBehaviour
{
    [SerializeField] private TMP_Text DialogueTxt, NameTxt;
    [SerializeField] private TMP_Text[] Ans = new TMP_Text[3];
    [SerializeField] private GameObject[] AnsButtons = new GameObject[3];
    [SerializeField] private string[] AnsAct = new string[3];
    private PlayerController Player;
    private Dialogues NPC;

    private void OnEnable()
    {
        Player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        Player.isPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    public void Begin(Dialogues.Dialogue info,string Name, Dialogues Interer)
    {
        NPC = Interer;
        NameTxt.text = Name;
        DialogueTxt.text = info.Text;

        for(int i = 0; i < info.Answers.Length; i++)
        {
            Ans[i].text = info.Answers[i];
            AnsAct[i] = info.AnswersActions[i];
        }
        for(int i = info.Answers.Length; i< Ans.Length; i++)
        {
            AnsButtons[i].SetActive(false);
            AnsAct[i] = "none";
        }
    }

    public void Exit()
    {
        Player.isPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        gameObject.SetActive(false);
    }

    public void GetAnswer(int number) 
    {
        string action = AnsAct[number - 1];

        switch(action){
            case "Exit":
                Exit();
                break;

            case "OpenMaxShop":
                if(Array.IndexOf(Player.QuickInventory, 3) == -1) 
                {
                    Player.AddItem(3); 
                    Exit();
                }
                else NPC.GetDialogue(1); 
                break;
                
        }
    }
}
