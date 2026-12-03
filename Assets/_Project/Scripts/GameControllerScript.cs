using UnityEngine;

public class GameControllerScript : MonoBehaviour
{
    public static GameControllerScript instance;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(this);
        }
        instance = this;
    }

    public GameObject player;

}
