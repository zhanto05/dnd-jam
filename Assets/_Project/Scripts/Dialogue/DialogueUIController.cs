using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        public Vector2 loveBarFillPos;
        public float loveBarTK;

        [Header("Cheer")]
        public Vector2 cheerPortraitSlideTime;
        public Rect cheerPortraitHidden;
        public Rect cheerPortraitRevealed;

        [Header("Reply")]
        public Vector2 replyBoxSlideTime;
        public Rect replyBoxHidden;
        public Rect replyBoxRevealed;

        public Color replyOptionsDefaultCol;
        public Color replyOptionsHighlightedCol;
        public float replyOptionsColK;


        public float replyHighlightBuffer;
        public Vector2 replyHighlightVelReq;
        public float replyDuration;

        [Header("General")]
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
    Image portraitRightEyes;
    [SerializeField]
    Image portraitRightBlush;
    float portraitRightBlushT;
    float portraitRightBlushTarget;

    [Header("Love Bar")]
    [SerializeField]
    RectTransform loveBarRect;
    [SerializeField]
    Image loveBarBg;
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

    [Header("Reply")]
    public bool replyActive;
    [SerializeField]
    RectTransform replyBoxRect;
    [SerializeField]
    TaggableText[] replyOptions;
    [SerializeField]
    Image[] replyOptionsImages;
    int correctIndex, wrongIndex1, wrongIndex2;

    [SerializeField]
    int highlightedIndex;
    int selectedIndex;
    float replyHighlightBufferTimer;
    bool replyBoxOut;
    bool hasReplied;

    

    void MouseSelection()
    {
        if (!replyBoxOut || replyHighlightBufferTimer > 0f)
        {
            replyHighlightBufferTimer -= Time.unscaledDeltaTime;
            return;
        }
        float mouseDeltaY = _playerInput.actions.FindAction("look").ReadValue<Vector2>().y;
        float mouseDir = Mathf.Sign(mouseDeltaY);
        if(Mathf.Abs(mouseDeltaY) > uiData.replyHighlightVelReq.x)
        {
            float moveAmt = 1f;
            if(Mathf.Abs(mouseDeltaY) > uiData.replyHighlightVelReq.y)
            {
                moveAmt = 2f;
            }
            highlightedIndex = Mathf.Clamp(highlightedIndex + Mathf.CeilToInt(mouseDir * moveAmt), 0, 2);
            replyHighlightBufferTimer = uiData.replyHighlightBuffer;
        }
    }
    //schizo
    public void ShuffleOptions(out int correct, out int wrong1, out int wrong2)
    {
        correct = 0; wrong1 = 1; wrong2 = 2;
        int[,] perms = { { 1, 2, 3 },
                            {1, 3, 2 },
                            {2, 1, 3 },
                            {2, 3, 1 },
                            {3, 1, 2 },
                            {3, 2, 1 }
                          };
        int sel = Random.Range(0, 6);
        for(int i = 0; i < 3; i++)
        {
            int num = perms[sel, i];
            switch (num)
            {
                case 1:
                    correct = i;
                    break;
                case 2:
                    wrong1 = i;
                    break;
                case 3:
                    wrong2 = i;
                    break;
            }
        }
    }
    
    public void StartReplyBox(MonsterDialogueData.DialogueOption data)
    {
        ShuffleOptions(out int corr, out int wr1, out int wr2);
        correctIndex = corr; wrongIndex1 = wr1; wrongIndex2 = wr2;
        replyOptions[correctIndex].SetText(data.rightAnswer, true);
        replyOptions[wrongIndex1].SetText(data.wrongAnswer1, true);
        replyOptions[wrongIndex2].SetText(data.wrongAnswer2, true);
        replyBoxOut = false;
        replyActive = true;
        highlightedIndex = 1;
        selectedIndex = -1;
        hasReplied = false;
    }

    [SerializeField]
    float loveT;
    float loveTVisual;
    float loveTVisualError()
    {
        return loveT - loveTVisual;
    }
    void SetLoveBarFill(float t)
    {
        float t_ = Mathf.Clamp01(t);
        loveBarFill.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(uiData.loveBarFillPos.x, uiData.loveBarFillPos.y, t_), loveBarFill.rectTransform.anchoredPosition.y);
    }

    float t;
    float tReply;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        t = 0f;
        UpdateUI();
    }

    float timeoutTimer;

    public enum DialogueState { Standby, Printing, Await, Response, Result, Finish};

    bool opened;

    BaseEnemyController monsterA, monsterB;
    
    MonsterDialogueData monsterAsker, monsterReplier;
    MonsterDialogueData.DialogueData dialogueData;
    MonsterDialogueData.DialogueOption currentDialogueOption, nextDialogueOption;
    public void BeginDialogue(BaseEnemyController monsterA_, BaseEnemyController monsterB_)
    {
        monsterA = monsterA_; monsterB = monsterB_;
        MonsterDialogueData monster1 = monsterA.dialogueData, monster2 = monsterB.dialogueData;
        portraitLeft.sprite = monster1.dialogueBackPortrait;
        monsterReplier = monster1;
        portraitRight.sprite = monster2.dialogueFrontPortrait;

        portraitRightEyes.enabled = monster2.portraitEyesSprite != null;
        if (monster2.portraitEyesSprite != null)
        {
            portraitRightEyes.sprite = monster2.portraitEyesSprite;
            ModifyRectTransform(portraitRightEyes.rectTransform, portraitRightEyes.rectTransform.rect, monster2.portraitEyesOffset, 1f);
        }
        else
        {
            portraitRightEyes.sprite = null;
        }

        portraitRightBlush.enabled = monster2.portraitBlushSprite != null;
        if (monster2.portraitBlushSprite != null)
        {
            portraitRightBlush.sprite = monster2.portraitBlushSprite;
            ModifyRectTransform(portraitRightBlush.rectTransform, portraitRightBlush.rectTransform.rect, monster2.portraitBlushOffset, 1f);
        }
        else
        {
            portraitRightBlush.sprite = null;
        }
        portraitRightBlushTarget = 0.5f;
        portraitRightBlushT = 0.5f;

        monsterAsker = monster2;
        dialogueData = monsterAsker.dialogueDataTest;
        currentDialogueOption = null;
        nextDialogueOption = null;
        t = 0f;
        mistakeCount = 0f;
        loveT = 0.5f;
        dialogueIndex = 0;
        textControl.visibleCharacters = 0;
        active = true;
        replyActive = false;
        opened = false;
        dateIsOver = false;
        RollDialogue();
        dialogueText = monsterAsker.dialogueOpener;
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
        monsterA = null;
        monsterB = null;
        monsterAsker = null;
        active = false;
    }

    float mistakeCount;

    // Update is called once per frame
    void Update()
    {
        replyBoxOut = tReply > uiData.replyBoxSlideTime.x + uiData.replyBoxSlideTime.y;
        if (active)
        {
            t = Mathf.Clamp(t + Time.unscaledDeltaTime * uiData.animSpeed, 0f, uiData.totalDuration);

            if (replyActive)
            {
                tReply = Mathf.Clamp(tReply + Time.unscaledDeltaTime * uiData.animSpeed, 0f, uiData.replyDuration);
            }
            else
            {
                tReply = 0f;
            }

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
                case DialogueState.Response:
                    if(replyBoxOut)
                    {
                        //reply box is in view, poll here!
                        MouseSelection();
                        if (_playerInput.actions.FindAction("attack").IsPressed() && !hasReplied)
                        {
                            selectedIndex = highlightedIndex;
                            if(selectedIndex == correctIndex)
                            {
                                //CORRECT!
                                loveT = Mathf.Clamp01(loveT+0.33f);
                                portraitRightBlushTarget = Mathf.Clamp01(portraitRightBlushTarget + 0.3f);
                                /*
                                replyActive = false;
                                if (dialogueIndex >= 2)
                                {
                                    GameControllerScript.instance.ExitDialogueScreen();
                                    timeoutTimer = 2f;
                                }
                                else
                                {
                                    AdvanceDialogue();
                                }*/
                            }
                            else
                            {
                                //Incorrect...
                                mistakeCount++;
                                loveT = Mathf.Clamp01(loveT - 0.33f * mistakeCount);
                                portraitRightBlushTarget = Mathf.Clamp01(portraitRightBlushTarget - 0.5f);
                            }
                            replyActive = false;
                            hasReplied = true;
                        }
                    }
                    if (hasReplied)
                    {
                        if (Mathf.Abs(loveTVisualError()) < 0.06f)
                        {
                            if (loveT == 0f)
                            {
                                OnFailDate();
                                //kicked out!
                            }
                            else if (loveT == 1f)
                            {
                                OnSucceedDate();
                                //success! got item
                            }
                            else
                            {
                                //continue...
                                AdvanceDialogue();
                            }
                        }
                        else
                        {
                            print(loveTVisualError());
                        }
                    }
                    break;
                case DialogueState.Result:
                    if (_playerInput.actions.FindAction("attack").IsPressed())
                    {
                        dialogState = DialogueState.Finish;
                    }
                    break;
                case DialogueState.Finish:
                    GameControllerScript.instance.ExitDialogueScreen();
                    timeoutTimer = 2f;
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
            replyActive = false;
            tReply = 0f;
            t = 0f;
            UpdateUI();
        }


        if (isInTimeout())
        {
            timeoutTimer -= Time.unscaledDeltaTime;
        }

        activePrev = active;
    }

    bool dateIsOver;
    public void OnSucceedDate()
    {
        dateIsOver = true;
        monsterA.isSolved = true;
        monsterB.isSolved = true;
        GameControllerScript.instance.GrantItem(monsterA.dialogueData.heldItem);
        monsterA.abilityGranted = true;
        monsterB.abilityGranted = true;
        StartDialogue(monsterAsker.dialogueSuccess);
    }
    public void OnFailDate()
    {
        dateIsOver = true;
        StartDialogue(monsterAsker.dialogueFail);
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
        portraitRightBlushT = Mathf.Lerp(portraitRightBlushT, portraitRightBlushTarget, Time.unscaledDeltaTime * 1f);
        portraitRightBlush.color = Color.Lerp(new Color(1f, 1f, 1f, 0.3f), new Color(1f, 0.7f, 0.7f, 1f), portraitRightBlushT);
        ModifyRectTransform(loveBarRect, uiData.loveBarHidden, uiData.loveBarRevealed, easeOutPow(tLoveBarSlide, 4f));
        if(tLoveBarSlide > 0.9f)
        {
            loveTVisual = Mathf.Lerp(loveTVisual, loveT, Time.unscaledDeltaTime * uiData.loveBarTK);
        }
        else 
        {
            loveTVisual = 0f;
        }
        SetLoveBarFill(loveTVisual);
        ModifyRectTransform(cheerImage.rectTransform, uiData.cheerPortraitHidden, uiData.cheerPortraitRevealed, tCheerPortraitSlide);
        cheerImage.rectTransform.eulerAngles = Vector3.forward * (7.5f + Mathf.Sign(Mathf.Sin(Time.unscaledTime * 5f)) * 7.5f);
        UpdateReplyUI();
    }

    void UpdateReplyUI()
    {
        float tReplyBoxSlide = scaledT(tReply, uiData.replyBoxSlideTime);

        ModifyRectTransform(replyBoxRect, uiData.replyBoxHidden, uiData.replyBoxRevealed, tReplyBoxSlide);

        for(int i = 0; i < 3; i++)
        {
            if(i == highlightedIndex)
            {
                replyOptionsImages[i].color = Color.Lerp(replyOptionsImages[i].color, uiData.replyOptionsHighlightedCol, Time.unscaledTime * uiData.replyOptionsColK);
            }
            else
            {
                replyOptionsImages[i].color = Color.Lerp(replyOptionsImages[i].color, uiData.replyOptionsDefaultCol, Time.unscaledTime * uiData.replyOptionsColK);
            }
        }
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
        if (dateIsOver)
        {
            dialogState = DialogueState.Result;
        }
        else
        {
            if (currentDialogueOption == null || (currentDialogueOption != null && currentDialogueOption.noReply))
            {
                dialogState = DialogueState.Await;
            }
            else
            {
                StartReplyBox(currentDialogueOption);
                dialogState = DialogueState.Response;
            }
        }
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
