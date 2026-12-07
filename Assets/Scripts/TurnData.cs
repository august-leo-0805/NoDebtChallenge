using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewTurnData", menuName = "NoDebt/Turn Data")]
public class TurnData : ScriptableObject
{
    public int turnNumber;
    public List<Sprite> bgImage;
    public List<Sprite> characterSprite;
    public List<Sprite> propSprite;

    [TextArea(2, 5)]
    public List<string> scenarioLines;

    public List<ChoiceData> choices;

    [Header("정답 후 시나리오 창에 이어 나올 추가 텍스트")]
    [TextArea(2, 5)]
    public List<string> aftermathLines;
}