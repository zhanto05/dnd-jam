using UnityEngine;
using UnityEngine.Events;

public class ItemLockScript : MonoBehaviour
{
    [SerializeField]
    public MonsterAbiliityData abiliityData;

    public bool unlocked;
    [SerializeField]
    GameObject disableOnUnlock;
    [SerializeField]
    UnityEvent invokeOnUnlock;
    public bool active;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnUnlock()
    {
        if (unlocked)
        {
            return;
        }
        unlocked = true;
        invokeOnUnlock.Invoke();
        if (disableOnUnlock != false)
        {
            disableOnUnlock.SetActive(false);
        }
    }
}
