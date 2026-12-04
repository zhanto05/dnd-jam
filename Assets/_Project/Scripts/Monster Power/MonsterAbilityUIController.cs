using UnityEngine;
using UnityEngine.UI;

public class MonsterAbilityUIController : MonoBehaviour
{
    public MonsterAbiliityController monsterAbiliityController;

    [SerializeField]
    Image[] abilityIconImages;
    [SerializeField]
    int selectedAbilityIconIndex;

    int LoopingIndexOffsetFromSelection(int offset)
    {
        int selected = monsterAbiliityController.selectedIndex;
        int count = monsterAbiliityController.abilityList.Count;
        if(count == 0)
        {
            //lol
            print("lol. lmao.");
            return -666;
        }
        int thing = (selected + offset) % count;
        if(thing >= 0)
        {
            return thing;
        }
        return count + thing;
    }
    int nfmod(int a, int b)
    {
        return a - b * Mathf.FloorToInt(a / b);
    }

    [SerializeField]
    Image upArrow;
    [SerializeField]
    Image downArrow;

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
        if(monsterAbiliityController.abilityList.Count == 0)
        {
            for (int i = 0; i < abilityIconImages.Length; i++)
            {
                abilityIconImages[i].sprite = null;
                abilityIconImages[i].color = Color.magenta;
            }
            return;
        }
        for(int i = 0; i < abilityIconImages.Length; i++)
        {
            int index = LoopingIndexOffsetFromSelection(i - selectedAbilityIconIndex);
            print(index);
            if(index != -666)
            {
                abilityIconImages[i].sprite = monsterAbiliityController.abilityList[index].abilityIcon;
                abilityIconImages[i].color = Color.white;
            }
        }
    }
}
