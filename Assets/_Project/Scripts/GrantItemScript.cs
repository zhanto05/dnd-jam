using UnityEngine;

public class GrantItemScript : MonoBehaviour
{

    public MonsterAbiliityData itemToGrant;
    public bool reusable;
    bool used;

    public void GrantItem()
    {
        if (used)
        {
            return;
        }
        if (!reusable)
        {
            used = true;
        }
        GameControllerScript.instance.GrantItem(itemToGrant);
    }
}
