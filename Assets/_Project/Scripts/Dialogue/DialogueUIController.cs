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
    [System.Serializable]
    public class DialogueUIData
    {
        [Header("Flash")]
        public Vector2 flashTime;
        public AnimationCurve flashCurve;
        public Gradient flashGradient;

        [Header("Transition")]
        public Vector2 transitionTime;
        public Rect transitionInitial;
        public Rect transitionFinal;

        [Header("Background")]
        public float backgroundEnableTime;


        [Header("Left Portrait")]
        public Vector2 portraitLeftSlideTime;
        public Rect portraitLeftHidden;
        public Rect portraitLeftRevealed;


        [Header("Right Portrait")]
        public Vector2 portraitRightSlideTime;
        public Rect portraitRightHidden;
        public Rect portraitRightRevealed;

        [Header("Lovebar")]
        public Vector2 loveBarSlideTime;
        public Rect loveBarHidden;
        public Rect loveBarRevealed;

        [Header("Cheer")]
        public Vector2 cheerPortraitSlideTime;
        public Rect cheerPortraitHidden;
        public Rect cheerPortraitRevealed;

        public float totalDuration;
        public float animSpeed;

        public float startTextTime;
    }

    public void ModifyRectTransform(RectTransform rectTransform, Rect a, Rect b, float t)
    {
        rectTransform.anchoredPosition = Vector2.Lerp(a.position, b.position, t);
        rectTransform.sizeDelta = Vector2.Lerp(a.size, b.size, t);
    }

    [SerializeField]
    DialogueUIData uiData;

    [Header("BG/Overlay")]
    [SerializeField]
    CanvasGroup parentGroup;
    [SerializeField]
    Image flashImage;

    [Header("Transition Effct")]
    [SerializeField]
    Image transitionImage;

    [Header("Background")]
    [SerializeField]
    Image bgImage;
    [SerializeField]
    Image[] bgImageOthers;

    [Header("Portraits")]
    [SerializeField]
    RectTransform portraitLeftRect;
    [SerializeField]
    Image portraitLeft;
    [SerializeField]
    RectTransform portraitRightRect;
    [SerializeField]
    Image portraitRight;
    [SerializeField]
    bool test;

    [Header("Love Bar")]
    [SerializeField]
    RectTransform loveBarRect;
    [SerializeField]
    Image loveBarFill;

    [Header("Text")]
    [SerializeField]
    TaggableText textControl;

    [SerializeField]
    float scrollSpeed;
    float timePerChar;

    [Header("Cheer Portrait")]
    [SerializeField]
    Image cheerImage;


    float t;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        t = 0f;
        UpdateUI();
    }

    float timeoutTimer;

    public enum DialogueState { Standby, Printing, Await, Response, Finish};

    bool opened;

    MonsterDialogueData monsterAsker, monsterReplier;
    MonsterDialogueData.DialogueData dialogueData;
    MonsterDialogueData.DialogueOption currentDialogueOption, nextDialogueOption;
    public void BeginDialogue(MonsterDialogueData monster1, MonsterDialogueData monster2)
    {
        portraitLeft.sprite = monster1.dialogueBackPortrait;
        monsterReplier = monster1;
        portraitRight.sprite = monster2.dialogueFrontPortrait;
        monsterAsker = monster2;
        dialogueData = monster2.dialogueDataTest;
        currentDialogueOption = null;
        nextDialogueOption = null;
        t = 0f;
        dialogueIndex = 0;
        textControl.visibleCharacters = 0;
        active = true;
        opened = false;
        RollDialogue();
        dialogueText = monster2.dialogueOpener;
        dialogState = DialogueState.Standby;
    }

    public void RollDialogue()
    {
        if(dialogueData == null)
        {
            return;
        }
        if(currentDialogueOption == null)
        {
            nextDialogueOption = dialogueData.dialogue[Random.Range(0, dialogueData.dialogue.Count)];
        }
        else
        {
            while(nextDialogueOption == null || nextDialogueOption == currentDialogueOption)
            {
                nextDialogueOption = dialogueData.dialogue[Random.Range(0, dialogueData.dialogue.Count)];
            }
        }
    }

    int dialogueIndex;
    void AdvanceDialogue()
    {
        if (nextDialogueOption != null)
        {
            currentDialogueOption = nextDialogueOption;
            RollDialogue();
            StartDialogue(currentDialogueOption.phrase);
            dialogueIndex++;
        }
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
            t = Mathf.Clamp(t + Time.unscaledDeltaTime * uiData.animSpeed, 0f, uiData.totalDuration);
            switch (dialogState)
            {
                case DialogueState.Standby:
                    if (t > uiData.startTextTime)
                    {
                        StartDialogue();
                    }
                    break;
                case DialogueState.Printing:
                    break;
                case DialogueState.Await:
                    if (_playerInput.actions.FindAction("attack").IsPressed())
                    {
                        if (dialogueIndex >= 2)
                        {
                            GameControllerScript.instance.ExitDialogueScreen();
                            timeoutTimer = 2f;
                        }
                        else
                        {
                            AdvanceDialogue();
                        }
                    }
                    break;
            }
            UpdateUI();
        }
        else
        {
            t = 0f;
            UpdateUI();
        }



        if (isInTimeout())
        {
            timeoutTimer -= Time.unscaledDeltaTime;
        }

        activePrev = active;
    }

    public void OnSuccess()
    {

    }

    public void UpdateUI()
    {
        float tFlash = scaledT(t, uiData.flashTime);
        float tTransition = scaledT(t, uiData.transitionTime);
        float tPortraitLeftSlide = scaledT(t, uiData.portraitLeftSlideTime);
        float tPortraitRightSlide = scaledT(t, uiData.portraitRightSlideTime);
        float tLoveBarSlide = scaledT(t, uiData.loveBarSlideTime);
        float tCheerPortraitSlide = scaledT(t, uiData.cheerPortraitSlideTime);


        parentGroup.alpha = t;
        flashImage.color = uiData.flashGradient.Evaluate(tFlash);
        ModifyRectTransform(transitionImage.rectTransform, uiData.transitionInitial, uiData.transitionFinal, tTransition);
        bool bgEnable = t > uiData.backgroundEnableTime;
        bgImage.enabled = bgEnable;
        for (int i = 0; i < bgImageOthers.Length; i++)
        {
            bgImageOthers[i].enabled = bgEnable;
        }
        ModifyRectTransform(portraitLeftRect, uiData.portraitLeftHidden, uiData.portraitLeftRevealed, easeOutPow(tPortraitLeftSlide, 3f));
        ModifyRectTransform(portraitRightRect, uiData.portraitRightHidden, uiData.portraitRightRevealed, easeOutPow(tPortraitRightSlide, 3f));
        ModifyRectTransform(loveBarRect, uiData.loveBarHidden, uiData.loveBarRevealed, easeOutPow(tLoveBarSlide, 4f));
        ModifyRectTransform(cheerImage.rectTransform, uiData.cheerPortraitHidden, uiData.cheerPortraitRevealed, tCheerPortraitSlide);
        cheerImage.rectTransform.eulerAngles = Vector3.forward * (7.5f + Mathf.Sign(Mathf.Sin(Time.unscaledTime * 5f)) * 7.5f);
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
        if (currentPrint != null)
        {
            StopCoroutine(currentPrint);
        }
        currentPrint = PrintText();
        StartCoroutine(currentPrint);
        dialogState = DialogueState.Printing;
    }
    public void StartDialogue(string newText)
    {
        dialogueText = newText;
        if (currentPrint != null)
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
    float scaledT(float t_, Vector2 timeData)
    {
        float min = timeData.x, max = min + timeData.y;
        return Mathf.Clamp01((t_ - min) / (max - min));
    }
}
