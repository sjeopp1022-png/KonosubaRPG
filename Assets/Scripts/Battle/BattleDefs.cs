using UnityEngine;

/// <summary>전투 파티의 인덱스와 캐릭터 표시 데이터.</summary>
public static class BattleDefs
{
    // ---- 파티 인덱스 ----
    public const int PartySize = 4;
    public const int Kazuma = 0;
    public const int Aqua = 1;
    public const int Megumin = 2;
    public const int Darkness = 3;

    // ---- 표시 데이터 ----
    public static readonly string[] Names = { "카즈마", "아쿠아", "메구밍", "다크니스" };
    public static readonly string[] Attacks = { "저격", "크리에이트 워터", "강타", "베기" };
    public static readonly string[] Skills = { "스틸", "화조풍월", "폭렬 마법", "디코이" };

    public static readonly Color[] Colors =
    {
        new Color(.45f, .85f, .4f),
        new Color(.35f, .75f, 1f),
        new Color(1f, .35f, .35f),
        new Color(1f, .8f, .3f)
    };
}
