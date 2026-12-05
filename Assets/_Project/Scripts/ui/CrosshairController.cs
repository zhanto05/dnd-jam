using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    public enum CrosshairState { Normal, Charm, Pair, Talk, Item, NoItem}
    public CrosshairState state;

    [SerializeField]
    Image crosshairImage;
    [SerializeField]
    Sprite crosshairNormalSprite;
    [SerializeField]
    Sprite crosshairCharmSprite;
    [SerializeField]
    Sprite crosshairPairSprite;
    [SerializeField]
    Sprite crosshairTalkSprite;
    [SerializeField]
    Sprite crosshairNoItemSprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetCrosshairState(CrosshairState newState)
    {
        state = newState;
        switch (state)
        {
            case CrosshairState.Normal:
                crosshairImage.sprite = crosshairNormalSprite;
                break;
            case CrosshairState.Charm:
                crosshairImage.sprite = crosshairCharmSprite;
                break;
            case CrosshairState.Pair:
                crosshairImage.sprite = crosshairPairSprite;
                break;
            case CrosshairState.Talk:
                crosshairImage.sprite = crosshairTalkSprite;
                break;
            case CrosshairState.NoItem:
                crosshairImage.sprite = crosshairNoItemSprite;
                break;
        }
    }
    public bool SetCrosshairStateItem(MonsterAbiliityData itemData)
    {
        if (GameControllerScript.instance.player.GetComponent<MonsterAbiliityController>().abilityList.Contains(itemData))
        {
            state = CrosshairState.Item;
            crosshairImage.sprite = itemData.abilityIcon;
            return true;
        }
        else
        {
            state = CrosshairState.NoItem;
            crosshairImage.sprite = crosshairNoItemSprite;
            return false;
        }
    }
}
