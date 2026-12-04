using UnityEngine;

public class InGameUIController : MonoBehaviour
{
    CanvasGroup group;
    public bool active;
    public void SetState(bool newState)
    {
        active = newState;
    }
    float t;
    [SerializeField]
    float animDuration;
    [SerializeField]
    float animSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        group = GetComponent<CanvasGroup>();
        SetState(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (active)
        {
            t = Mathf.Clamp(t + Time.unscaledDeltaTime * animSpeed, 0f, animDuration);
        }
        else
        {
            t = Mathf.Clamp(t - Time.unscaledDeltaTime * animSpeed, 0f, animDuration);
        }
        group.alpha = Mathf.Clamp01(t/animDuration);
    }
}
