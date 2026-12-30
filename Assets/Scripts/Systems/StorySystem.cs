using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>홈과 에피소드 패널의 대사 진행.</summary>
public class StorySystem : MonoBehaviour
{
    public static StorySystem Instance { get; private set; }

    [Header("스토리 데이터")]
    public List<StoryData> storyLines = new List<StoryData>();

    [Header("연결")]
    public DialogueBox storyDialogueBox;
    public HomeManager homeManager;

    private int currentIndex;
    private Action onFinished;
    private string finalButtonText;
    private bool playing;

    private void OnEnable()
    {
        if (Instance == null)
            Instance = this;
    }

    private void OnDisable()
    {
        if (Instance == this)
            Instance = null;
    }

    public void StartStory()
    {
        if (!TryPlay(null) && homeManager != null)
            homeManager.EndStory();
    }

    public bool TryPlay(Action finished, string completionLabel = "다음")
    {
        DialogueSystem dialogue = DialogueSystem.Instance;
        if (!isActiveAndEnabled || storyLines == null || storyLines.Count == 0 ||
            storyDialogueBox == null || storyDialogueBox.nextButton == null || dialogue == null)
            return false;

        if (playing)
            return true;

        currentIndex = 0;
        onFinished = finished;
        finalButtonText = completionLabel;
        playing = true;
        dialogue.SetDialogueBox(storyDialogueBox);
        dialogue.SetNextAction(NextLine);
        ShowCurrentLine();
        return true;
    }

    public void NextLine()
    {
        if (!playing)
            return;

        currentIndex++;

        if (currentIndex >= storyLines.Count)
        {
            FinishStory();
            return;
        }

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        StoryData data = storyLines[currentIndex];

        if (storyDialogueBox.nextLabel != null)
            storyDialogueBox.nextLabel.text = currentIndex == storyLines.Count - 1 ? finalButtonText : "다음";

        if (BackgroundManager.Instance != null)
            BackgroundManager.Instance.ChangeBackground(data.background);

        ShowCharacters(data);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBGM(data.bgm);
            AudioManager.Instance.PlaySFX(data.sfx);
        }

        if (DialogueSystem.Instance != null)
            DialogueSystem.Instance.ShowDialogue(data.speaker, data.dialogue);
    }

    private static void ShowCharacters(StoryData data)
    {
        CharacterManager characters = CharacterManager.Instance;

        if (characters == null)
            return;

        characters.ShowLeft(data.leftCharacter);
        characters.ShowRight(data.rightCharacter);

        switch (data.speakerPosition)
        {
            case SpeakerPosition.Left:
                characters.HighlightLeft();
                break;

            case SpeakerPosition.Right:
                characters.HighlightRight();
                break;

            default: // None: 나레이션
                characters.HighlightBoth();
                break;
        }
    }

    private void FinishStory()
    {
        playing = false;

        if (DialogueSystem.Instance != null)
            DialogueSystem.Instance.HideDialogue();

        if (CharacterManager.Instance != null)
            CharacterManager.Instance.HideAll();

        Action finished = onFinished;
        onFinished = null;
        if (finished != null)
            finished();
        else if (homeManager != null)
            homeManager.EndStory();
    }
}
