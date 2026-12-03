using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.InputSystem;

public class DialogueUIController : MonoBehaviour
{
    public bool active;
    bool activePrev;
    public DialogueState dialogState;
    [SerializeField]
    PlayerInput _playerInput;

    [Header("BG/Overlay")]
    [SerializeField]
    CanvasGroup parentGroup;
    [Header("Portraits")]
    [SerializeField]
    Image portraitLeft;
    [SerializeField]
    Image portraitRight;

    [Header("Text")]
    [SerializeField]
    TaggableText textControl;

    [SerializeField]
    float scrollSpeed;
    float timePerChar;


    [SerializeField]
    bool test;
    [SerializeField]
    Rect portraitLeftHidden;
    [SerializeField]
    Rect portraitLeftRevealed;
    [SerializeField]
    Rect portraitRightHidden;
    [SerializeField]
    Rect portraitRightRevealed;

    float t;
    [SerializeField]
    float animSpeed;
    [SerializeField]
    float openDuration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    float timeoutTimer;

    public enum DialogueState { Standby, Printing, Await, Response, Finish};

    bool opened;
    public void BeginDialogue(MonsterDialogueData monster1, MonsterDialogueData monster2)
    {
        portraitLeft.sprite = monster1.dialoguePortrait;
        portraitRight.sprite = monster2.dialoguePortrait;

        dialogueText = monster1.dialogueOpener[Random.Range(0, monster1.dialogueOpener.Length)];
        t = 0f;
        textControl.visibleCharacters = 0;
        active = true;
        opened = false;
        dialogState = DialogueState.Standby;
    }
    public void ExitDialogue()
    {
        active = false;
    }
    // Update is called once per frame
    void Update()
    {
        if (active)
        {
            t = Mathf.Clamp(t + Time.unscaledDeltaTime * animSpeed, 0f, openDuration);
            switch (dialogState)
            {
                case DialogueState.Standby:
                    if(t > 0.9f)
                    {
                        StartDialogue();
                    }
                    break;
                case DialogueState.Printing:
                    break;
                case DialogueState.Await:
                    if (_playerInput.actions.FindAction("attack").IsPressed())
                    {
                        GameControllerScript.instance.ExitDialogueScreen();
                        timeoutTimer = 2f;
                    }
                    break;
            }
        }
        else
        {
            t = Mathf.Clamp(t - Time.unscaledDeltaTime * animSpeed, 0f, openDuration);
        }

        parentGroup.alpha = t;
        portraitLeft.rectTransform.anchoredPosition = Vector2.Lerp(portraitLeftHidden.position, portraitLeftRevealed.position, easeOutPow(scaledT(t, 0f, 1f), 4f));
        portraitLeft.rectTransform.sizeDelta = Vector2.Lerp(portraitLeftHidden.size, portraitLeftRevealed.size, scaledT(t, 0.5f, 1f));
        portraitRight.rectTransform.anchoredPosition = Vector2.Lerp(portraitRightHidden.position, portraitRightRevealed.position, easeOutPow(scaledT(t, 0f, 1f), 4f));
        portraitRight.rectTransform.sizeDelta = Vector2.Lerp(portraitRightHidden.size, portraitRightRevealed.size, scaledT(t, 0.5f, 1f));

        if(isInTimeout())
        {
            timeoutTimer -= Time.unscaledDeltaTime;
        }

        activePrev = active;
    }

    public bool isInTimeout()
    {
        return timeoutTimer > 0f;
    }

    float easeOutPow(float t_, float pow)
    {
        return Mathf.Pow(t_, pow);
    }
    float easeOutElastic(float t_)
    {
        const float c4 = (2f * Mathf.PI) / 3f;
        return t_ == 0f ? 0f : (t_ == 1f ? 1f : (Mathf.Pow(2f, -10f * t_) * Mathf.Sin((t_ * 10f - 0.75f) * c4) + 1f));
    }

    [Multiline]
    public string dialogueText;

    IEnumerator currentPrint;

    public void StartDialogue()
    {
        if(currentPrint != null)
        {
            StopCoroutine(currentPrint);
        }
        currentPrint = PrintText();
        StartCoroutine(currentPrint);
        dialogState = DialogueState.Printing;
    }

    IEnumerator PrintText()
    {
        textControl.SetText(dialogueText, out string rawText);
        timePerChar = 1f / scrollSpeed;
        textControl.visibleCharacters = 0;
        float textTimer = 0f;
        float delayAmt = 0f;
        for(int i = 0; i < rawText.Length; i++)
        {
            textControl.visibleCharacters = i;
            foreach(TagObject tag in textControl.parsedTags)
            {
                switch (tag.Name)
                {
                    case "delay":
                        if(tag.startIndex == i-1)
                        {
                            if(tag.Properties.Count == 0)
                            {
                                delayAmt = 0.25f;
                            }
                            else
                            {
                                float.TryParse(tag.Properties[0].value, out delayAmt);
                            }
                        }
                        break;
                }
            }
            while(textTimer < timePerChar + delayAmt)
            {
                textTimer += Time.unscaledDeltaTime;
                int over = Mathf.FloorToInt((textTimer - timePerChar - delayAmt) / timePerChar);
                if (over > 0)
                {
                    //i = Mathf.Clamp(i + over, 0, rawText.Length - 1);
                    /*this is SUPPOSED to prevent cases where deltaTime is higher than the time
                     * it takes to print one character, causing slower text on slower devices
                     * but it causes issues with the delay tag due to skipping over its index
                    */
                }
                yield return new WaitForEndOfFrame();
            }
            delayAmt = 0f;
            textTimer = 0f;
        }
        textControl.visibleCharacters = rawText.Length;
        dialogState = DialogueState.Await;
        //if there are responses, go to DialogueState.Response instead
    }

    float scaledT(float t_, float min, float max)
    {
        return Mathf.Clamp01((t_ - min) / (max - min));
    }
}
