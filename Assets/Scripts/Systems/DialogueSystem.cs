using System;
using System.Collections;
using UnityEngine;

/// <summary>대사 출력(타이핑 효과)과 Next 버튼 처리를 담당한다.</summary>
public class DialogueSystem : Singleton<DialogueSystem>
{
    [Header("타이핑 속도")]
    public float typingSpeed = 0.03f;

    private DialogueBox currentDialogueBox;
    private Coroutine typingCoroutine;
    private bool isTyping;
    private Action nextAction;

    // 사용할 DialogueBox 지정
    public void SetDialogueBox(DialogueBox dialogueBox)
    {
        if (currentDialogueBox != null && currentDialogueBox.nextButton != null)
            currentDialogueBox.nextButton.onClick.RemoveListener(Next);

        currentDialogueBox = dialogueBox;

        if (currentDialogueBox != null && currentDialogueBox.nextButton != null)
        {
            currentDialogueBox.nextButton.onClick.RemoveListener(Next); // 중복 등록 방지
            currentDialogueBox.nextButton.onClick.AddListener(Next);
        }
    }

    // 다음 버튼을 눌렀을 때 실행할 동작 지정
    public void SetNextAction(Action action) => nextAction = action;

    // 대사 출력
    public void ShowDialogue(string speaker, string dialogue)
    {
        if (currentDialogueBox == null)
            return;

        currentDialogueBox.gameObject.SetActive(true);

        if (currentDialogueBox.nameText != null)
            currentDialogueBox.nameText.text = speaker;

        StopTyping();
        typingCoroutine = StartCoroutine(TypeText(dialogue));
    }

    // 타이핑 중이면 전체 출력, 아니면 다음 동작 실행
    public void Next()
    {
        if (currentDialogueBox == null)
            return;

        if (isTyping)
        {
            CompleteTyping();
            return;
        }

        nextAction?.Invoke();
    }

    // 대사창 숨기기
    public void HideDialogue()
    {
        StopTyping();

        if (currentDialogueBox != null)
            currentDialogueBox.gameObject.SetActive(false);
    }

    // ---------- 타이핑 ----------

    private IEnumerator TypeText(string dialogue)
    {
        var text = currentDialogueBox.dialogueText;

        if (text == null)
            yield break;

        isTyping = true;

        // 전체 문장을 넣고 보이는 글자 수만 늘린다. (문자열 재생성 없음, 리치텍스트 태그 안전)
        text.text = dialogue;
        text.maxVisibleCharacters = 0;
        text.ForceMeshUpdate();

        int total = text.textInfo.characterCount;
        var wait = new WaitForSecondsRealtime(typingSpeed);

        for (int visible = 1; visible <= total; visible++)
        {
            text.maxVisibleCharacters = visible;
            yield return wait;
        }

        CompleteTyping();
    }

    private void CompleteTyping()
    {
        StopTyping();

        if (currentDialogueBox != null && currentDialogueBox.dialogueText != null)
            currentDialogueBox.dialogueText.maxVisibleCharacters = int.MaxValue;
    }

    private void StopTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;
    }
}
