using UnityEngine;
using System.Collections;

public class SubtitileController : MonoBehaviour
{
    public static SubtitileController instance;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(this);
        }
        instance = this;
    }

    [SerializeField]
    TaggableText textObj;
    [SerializeField]
    CanvasGroup group;


    IEnumerator currentText;
    public void DoSubtitle(string subText, float displayTime)
    {
        if(currentText != null)
        {
            StopCoroutine(currentText);
        }
        time = displayTime; text = subText;
        currentText = UpdateText();
        StartCoroutine(currentText);
    }

    float time; string text;
    IEnumerator UpdateText()
    {
        float time_ = time;
        string text_ = text;
        float timer = 0f;
        textObj.SetText(text_, true);
        while (timer < 0.3f)
        {
            timer += Time.deltaTime;
            group.alpha = Mathf.Clamp01(timer / 0.3f);
            yield return new WaitForEndOfFrame();
        }
        timer = 0f;
        while (timer < time_)
        {
            timer += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        timer = 0f; while (timer < time_)
        {
            timer += Time.deltaTime;
            group.alpha = 1f-Mathf.Clamp01(timer / 0.3f);
            yield return new WaitForEndOfFrame();
        }


    }
}
