using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LineStatChange
{
    public int creditChange;
    public int balanceChange;
    public int mentalChange;
    public int favorabilityChange;
}

[CreateAssetMenu(fileName = "NewTurnData", menuName = "NoDebt/Turn Data")]
public class TurnData : ScriptableObject
{
    [Header("Sprites")]
    public List<Sprite> bgImage;
    public List<Sprite> characterSprite;
    public List<Sprite> propSprite;

    [Header("Scenario")]
    [TextArea(2, 5)]
    public List<string> scenarioLines;

    public List<LineStatChange> lineStatChanges;

    [Header("BGM")]
    public AudioClip turnBgm;

    [Header("Choice")]
    public List<ChoiceData> choices;

    [Header("정답 후 시나리오 창에 이어 나올 추가 텍스트")]
    [TextArea(2, 5)]
    public List<string> aftermathLines;
}