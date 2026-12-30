using System;
using System.Collections.Generic;
using System.Linq;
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
    private IReadOnlyList<StoryData> currentLines;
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
        if (playing)
            return;

        if (!TryPlay(null, "튜토리얼 시작") && homeManager != null)
            homeManager.EndStory();
    }

    public bool TryPlay(Action finished, string completionLabel = "다음")
        => TryPlay(storyLines, finished, completionLabel);

    public bool TryPlay(IReadOnlyList<StoryData> lines, Action finished, string completionLabel = "다음")
    {
        DialogueSystem dialogue = DialogueSystem.Instance;
        if (playing || !isActiveAndEnabled || lines == null || lines.Count == 0 || lines.Any(line => line == null) ||
            storyDialogueBox == null || storyDialogueBox.dialogueText == null ||
            storyDialogueBox.nextButton == null || dialogue == null)
            return false;

        currentLines = lines;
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

        if (currentIndex >= currentLines.Count)
        {
            FinishStory();
            return;
        }

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        StoryData data = currentLines[currentIndex];

        if (storyDialogueBox.nextLabel != null)
            storyDialogueBox.nextLabel.text = currentIndex == currentLines.Count - 1 ? finalButtonText : "다음";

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
        currentLines = null;

        DialogueSystem dialogue = DialogueSystem.Instance;
        if (dialogue != null)
        {
            dialogue.HideDialogue();
            dialogue.SetNextAction(null);
            dialogue.SetDialogueBox(null);
        }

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
