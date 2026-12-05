using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "MonsterDialogueData", menuName = "Scriptable Objects/MonsterDialogueData")]
public class MonsterDialogueData : ScriptableObject
{
    public BaseEnemyController.MonsterType type;
    public enum Temper { Angry, Pickme, Sad};
    public Temper temper;

    public DialogueData dialogueDataTest;

    public string dialogueOpener;
    public string dialogueSuccess;
    public string dialogueFail;

    [System.Serializable]
    public class DialogueData
    {
        public List<DialogueOption> dialogue;
    }

    public string speciesName;
    public Sprite dialogueFrontPortrait;
    public Sprite portraitEyesSprite;
    public Vector3 portraitEyesOffset;

    public Sprite portraitBlushSprite;
    public Vector3 portraitBlushOffset;

    public Sprite dialogueBackPortrait;

    public MonsterAbiliityData heldItem;

    [System.Serializable]
    public class DialogueOption
    {
        
        [Multiline]
        public string phrase;
        public bool noReply;
        [Multiline]
        public string rightAnswer;
        [Multiline]
        public string wrongAnswer1;
        [Multiline]
        public string wrongAnswer2;
    }
    [SerializeField]
    string toJson;

    [SerializeField]
    bool doLoadDromJson;
    [SerializeField]
    string fromJson;

    private void OnValidate()
    {
        if (dialogueDataTest != null)
        {
            toJson = ToJson(dialogueDataTest);
        }
        if (doLoadDromJson && !string.IsNullOrEmpty(fromJson))
        {
            dialogueDataTest = LoadFromJson(fromJson);
            fromJson = null;
            doLoadDromJson = false;
        }
    }

    public string ToJson(DialogueData dialogueDatas)
    {
        return JsonUtility.ToJson(dialogueDatas, true);
    }

    public DialogueData LoadFromJson(string text)
    {
        MonsterDialogueData.DialogueData dialogueData = JsonUtility.FromJson<DialogueData>(fromJson);
        return dialogueData;
    }

}
