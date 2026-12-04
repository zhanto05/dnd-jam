using UnityEngine;
using UnityEngine.UI;

public class MonsterAbilityUIController : MonoBehaviour
{
    public MonsterAbiliityController monsterAbiliityController;

    [SerializeField]
    Image[] abilityIconImages;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateAbilityIcons();
    }

    void UpdateAbilityIcons()
    {
        for(int i = 0; i < abilityIconImages.Length; i++)
        {
            abilityIconImages[i].sprite = null;
            abilityIconImages[i].color = Color.clear;
            if (i < monsterAbiliityController.abilityList.Count && monsterAbiliityController.abilityList[i] != null)
            {
                abilityIconImages[i].sprite = monsterAbiliityController.abilityList[i].abilityIcon;
                abilityIconImages[i].color = Color.white;
            }
        }
    }
}
