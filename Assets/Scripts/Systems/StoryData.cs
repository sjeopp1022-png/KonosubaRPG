using UnityEngine;

public enum SpeakerPosition
{
    None,
    Left,
    Right
}

[System.Serializable]
public class StoryData
{
    [Header("화자")]
    public string speaker;

    [TextArea(2, 5)]
    public string dialogue;

    [Header("캐릭터")]
    public Sprite leftCharacter;
    public Sprite rightCharacter;

    [Header("화자 위치")]
    public SpeakerPosition speakerPosition;

    [Header("배경")]
    public Sprite background;

    [Header("사운드")]
    public AudioClip bgm;
    public AudioClip sfx;
}
