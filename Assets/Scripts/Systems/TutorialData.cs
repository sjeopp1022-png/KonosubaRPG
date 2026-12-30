using UnityEngine;

[System.Serializable]
public class TutorialData
{
    [Header("화자")]
    public string speaker;

    [TextArea(2, 5)]
    public string dialogue;

    [Header("캐릭터")]
    public Sprite leftCharacter;
    public Sprite rightCharacter;

    [Header("배경")]
    public Sprite background;

    [Header("사운드")]
    public AudioClip bgm;
    public AudioClip sfx;
}
