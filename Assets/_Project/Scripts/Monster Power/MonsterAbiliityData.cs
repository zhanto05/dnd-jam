using UnityEngine;

[CreateAssetMenu(fileName = "MonsterAbiliityData", menuName = "Scriptable Objects/MonsterAbiliityData")]
public class MonsterAbiliityData : ScriptableObject
{
    public string abilityName;
    public Sprite abilityIcon;
    public BaseEnemyController.MonsterType monsterType;
}
