using UnityEngine;
using System;

public class Dialogues : MonoBehaviour
{
    [SerializeField] private GameObject DialogueWindow;
    [SerializeField] private Dialogue[] dialoguesRu, dialoguesEng;
    [SerializeField] private int CharacterID;
    private string characterName;

    private string[] CharactersEng = {"Max Seller", ""};
    private string[] CharactersRu = {"Продавец Максим", ""};

    [Serializable]
    public struct Dialogue
    {
        public int ID;
        public int Language;
        public int Anim;
        public string Text;
        public string[] Answers;
        public string[] AnswersActions;
    }
    
    public void StartDialogue()
    {
        DialogueWindow.SetActive(true);

        switch (Application.systemLanguage)
        {
            case SystemLanguage.English:
                DialogueWindow.GetComponent<DialogueWindowController>().Begin(dialoguesEng[0], CharactersEng[CharacterID-1], this);
                break;

            case SystemLanguage.Russian:
                DialogueWindow.GetComponent<DialogueWindowController>().Begin(dialoguesRu[0], CharactersRu[CharacterID], this);
                break;
        }
    }
    public void GetDialogue(int ID)
    {
        switch (Application.systemLanguage)
        {
            case SystemLanguage.English:
                DialogueWindow.GetComponent<DialogueWindowController>().Begin(dialoguesEng[ID], CharactersEng[CharacterID-1], this);
                break;

            case SystemLanguage.Russian:
                DialogueWindow.GetComponent<DialogueWindowController>().Begin(dialoguesRu[ID], CharactersRu[CharacterID], this);
                break;
        }
    }
}
