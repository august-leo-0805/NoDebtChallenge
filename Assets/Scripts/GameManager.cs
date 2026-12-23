using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("--- Route Data ---")]
    public RouteData doYoonRoute;
    public RouteData seoYeonRoute;

    [Header("--- Current Game ---")]
    public RouteData currentRoute;
    public int currentTurnIndex = 0;

    [Header("--- Current Stats ---")]
    public int creditScore;
    public int balance;
    public int mental;
    public int favorability;

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        ReturnToGameStart();
    }

    public void SelectDoYoonRoute()
    {
        StartRoute(doYoonRoute);
    }

    public void SelectSeoYeonRoute()
    {
        StartRoute(seoYeonRoute);
    }

    void StartRoute(RouteData route)
    {
        if (route == null) { Debug.LogError("RouteData가 할당되지 않았습니다!"); return; }

        currentRoute = route;
        currentTurnIndex = 0;

        creditScore = route.initialCreditScore;
        balance = route.initialBalance;
        mental = route.initialMental;
        favorability = route.initialFavorability;

        UIManager.Instance.ShowGamePanel();
        AudioManager.Instance.PlayBGM(route.routeBgm);
        LoadTurn(currentTurnIndex);
    }

    public void LoadTurn(int index)
    {
        if (index >= currentRoute.turnList.Count) { ShowEnding(); return; }

        TurnData data = currentRoute.turnList[index];

        if (data.choices != null && data.choices.Count > 0)
        {
            for (int i = 0; i < data.choices.Count; i++)
            {
                int randomIndex = Random.Range(i, data.choices.Count);
                var temp = data.choices[i];
                data.choices[i] = data.choices[randomIndex];
                data.choices[randomIndex] = temp;
            }
        }

        UIManager.Instance.UpdateTurnUI(data);
    }

    // 선택지 선택 시 처리
    public void OnSelectChoice(ChoiceData choice)
    {
        if (choice.isCorrect)
        {
            AudioManager.Instance.PlayCorrect();

            // 1. 스탯 변동 반영
            creditScore += choice.creditChange;
            balance += choice.balanceChange;
            mental += choice.mentalChange;
            favorability += choice.favorabilityChange;

            UIManager.Instance.UpdateStatUI();

            // 2. 현재 턴에 추가 텍스트가 있는지 확인
            TurnData currentTurn = GetCurrentTurnData();
            if (currentTurn != null && currentTurn.aftermathLines != null && currentTurn.aftermathLines.Count > 0)
            {
                // 추가 텍스트를 시나리오 창에 이어서 출력
                UIManager.Instance.PlayExtraLines(currentTurn.aftermathLines);
            }
            else { NextTurn(); }
        }
        else
        {
            AudioManager.Instance.PlayWrong();
            UIManager.Instance.ShowWrongFeedbackPopup(choice.wrongReason, choice.hintText);
        }
    }

    void ShowEnding()
    {
        UIManager.Instance.ShowEndingUI();
    }

    public void ReturnToGameStart()
    {
        currentRoute = null;
        currentTurnIndex = 0;

        AudioManager.Instance.PlayBGM(AudioManager.Instance.titleBgm);
        UIManager.Instance.ShowGameStartPanel();
    }

    public void ReturnToRouteSelect()
    {
        currentRoute = null;
        currentTurnIndex = 0;

        AudioManager.Instance.PlayBGM(AudioManager.Instance.titleBgm);
        UIManager.Instance.ShowRouteSelectPanel();
    }

    public void ReStart()
    {
        if (currentRoute != null) { StartRoute(currentRoute); }
        else { ReturnToRouteSelect(); }
    }

    public void GameQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif

    }
    public TurnData GetCurrentTurnData()
    {
        if (currentRoute != null && currentTurnIndex < currentRoute.turnList.Count) { return currentRoute.turnList[currentTurnIndex]; }

        return null;
    }

    public void NextTurn()
    {
        currentTurnIndex++;
        LoadTurn(currentTurnIndex);
    }

    public void ApplyLineStatChange(LineStatChange change)
    {
        creditScore += change.creditChange;
        balance += change.balanceChange;
        mental += change.mentalChange;
        favorability += change.favorabilityChange;

        UIManager.Instance.UpdateStatUI();
    }

}