using UnityEngine;

[CreateAssetMenu(fileName = "MonsterDialogueData", menuName = "Scriptable Objects/MonsterDialogueData")]
public class MonsterDialogueData : ScriptableObject
{
    public TestMonsterController.MonsterType type;
    public string speciesName;
    public Sprite dialoguePortrait;
    public string[] dialogueOpener;
    public string[] dialogueResponse;
}
