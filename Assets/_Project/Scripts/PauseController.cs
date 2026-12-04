using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    public static PauseController instance;
    [SerializeField]
    CanvasGroup pauseCanvas;
    [SerializeField]
    PlayerInput input_;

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

    public void TogglePause()
    {
        if (dialoguePause) {
            return;
        }
        if (gamePause)
        {
            Unpause();
            return;
        }
        Pause();
    }

    public void Pause()
    {
        gamePause = true;
        GameControllerScript.instance.gameUIController.SetState(false);
    }

    public void Unpause()
    {
        gamePause = false;
        GameControllerScript.instance.gameUIController.SetState(true);
    }

    public void SetDialoguePause(bool state)
    {
        dialoguePause = state;
        GameControllerScript.instance.gameUIController.SetState(!state);
    }

    float t;
    float animDuration = 1f;
    float animSpeed = 5f;
    bool pausePressedPrev;
    bool pausePressed;
    // Update is called once per frame
    void Update()
    {
        pausePressedPrev = pausePressed;
        pausePressed = input_.actions.FindAction("Pause").IsPressed();
        bool pauseDown = pausePressed && !pausePressedPrev;
        if (pauseDown)
        {
            print("pause down");
        }
        if (pauseDown)
        {
            TogglePause();
        }
        if (isPaused())
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
        if (gamePause)
        {
            t = Mathf.Clamp(t + Time.unscaledDeltaTime * animSpeed, 0f, animDuration);
        }
        else
        {
            t = Mathf.Clamp(t - Time.unscaledDeltaTime * animSpeed, 0f, animDuration);
        }
        pauseCanvas.alpha = Mathf.Clamp01(t / animDuration);
    }
}
