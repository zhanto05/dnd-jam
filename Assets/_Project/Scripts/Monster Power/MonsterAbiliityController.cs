using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class MonsterAbiliityController : MonoBehaviour
{
    [SerializeField]
    public List<MonsterAbiliityData> abilityList;

    public PlayerInput _input;
    public int selectedIndex;
    
    void ScrollAbilities(int inputDir)
    {
        if(inputDir == 0)
        {
            return;
        }
        if(abilityList.Count == 0)
        {
            return;
        }
        selectedIndex += inputDir;
        if(selectedIndex < 0)
        {
            selectedIndex = abilityList.Count - 1;
        }
        if(selectedIndex > abilityList.Count - 1)
        {
            selectedIndex = 0;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!PauseController.instance.isPaused())
        {
            Scroll();
        }
    }

    [SerializeField]
    float scrollBufferWindow = 0.1f;

    float scrollBufferDir;
    float scrollBufferTimer;
    void Scroll()
    {
        float scroll_ = _input.actions.FindAction("scroll").ReadValue<float>(); int scrollInput = 0;
        if (scrollBufferTimer > scrollBufferWindow)
        {

            if (Mathf.Abs(scroll_) > 0.25f)
            {
                float scrollDir = Mathf.Sign(scroll_);
                scrollInput = Mathf.CeilToInt(scroll_);
                scrollBufferTimer = 0f;
                scrollBufferDir = scrollDir;
            }
            ScrollAbilities(scrollInput);
        }
        else
        {
            scrollBufferTimer += Time.deltaTime;
        }
    }
}
