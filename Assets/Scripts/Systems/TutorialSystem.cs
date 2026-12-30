using System.Collections.Generic;
using UnityEngine;

/// <summary>Home 튜토리얼 진행.</summary>
public class TutorialSystem : Singleton<TutorialSystem>
{
    [Header("튜토리얼 데이터")]
    public List<TutorialData> tutorialLines = new List<TutorialData>();

    [Header("연결")]
    public DialogueBox tutorialDialogueBox;
    public HomeManager homeManager;

    private int currentIndex;

    public void StartTutorial()
    {
        currentIndex = 0;

        if (tutorialLines.Count == 0)
        {
            Debug.LogWarning("[TutorialSystem] 튜토리얼 대사가 비어 있어 바로 종료합니다.");
            FinishTutorial();
            return;
        }

        if (DialogueSystem.Instance != null)
        {
            DialogueSystem.Instance.SetDialogueBox(tutorialDialogueBox);
            DialogueSystem.Instance.SetNextAction(NextLine);
        }

        ShowCurrentLine();
    }

    public void NextLine()
    {
        currentIndex++;

        if (currentIndex >= tutorialLines.Count)
        {
            FinishTutorial();
            return;
        }

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        TutorialData data = tutorialLines[currentIndex];

        if (CharacterManager.Instance != null)
        {
            CharacterManager.Instance.ShowLeft(data.leftCharacter);
            CharacterManager.Instance.ShowRight(data.rightCharacter);
            CharacterManager.Instance.HighlightBoth();
        }

        if (BackgroundManager.Instance != null)
            BackgroundManager.Instance.ChangeBackground(data.background);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(data.bgm);
            AudioManager.Instance.PlaySFX(data.sfx);
        }

        if (DialogueSystem.Instance != null)
            DialogueSystem.Instance.ShowDialogue(data.speaker, data.dialogue);
    }

    private void FinishTutorial()
    {
        Debug.Log("튜토리얼 종료");

        if (DialogueSystem.Instance != null)
            DialogueSystem.Instance.HideDialogue();

        if (CharacterManager.Instance != null)
            CharacterManager.Instance.HideAll();

        if (homeManager != null)
            homeManager.EndTutorial();
    }
}
