using UnityEngine;
using TMPro;
using System;

public class Dialogues : MonoBehaviour
{
    [SerializeField] private GameObject DialogueWindow;
    [SerializeField] private Dialogue[] dialoguesRu;
    [SerializeField] private Dialogue[] dialoguesEng;
    [SerializeField] private int CharacterID;
    private string characterName;

    private string[] CharactersEng = {"MaxSeller"};
    private string[] CharactersRu = {"Продавец Максим"};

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
                DialogueWindow.GetComponent<DialogueWindowController>().Begin(dialoguesEng[0]);
                break;

            case SystemLanguage.Russian:
                DialogueWindow.GetComponent<DialogueWindowController>().Begin(dialoguesRu[0]);
                break;
        }
    }
}
