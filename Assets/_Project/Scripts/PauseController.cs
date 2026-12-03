using UnityEngine;

public class PauseController : MonoBehaviour
{
    public static PauseController instance;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(this);
        }
        instance = this;
    }

    public bool dialoguePause;
    public bool gamePause;

    public bool isPaused()
    {
        return dialoguePause || gamePause;
    }

    public void Pause()
    {
        gamePause = true;
    }

    public void Unpause()
    {
        gamePause = false;
    }

    public void SetDialoguePause(bool state)
    {
        dialoguePause = state;
    }

    // Update is called once per frame
    void Update()
    {
        if(isPaused())
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }
}
