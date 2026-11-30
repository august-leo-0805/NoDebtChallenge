using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("--- Main Panel ---")]
    public GameObject gameStartPanel;
    public GameObject routeSelectPanel;
    public GameObject gamePanel;
    public GameObject feedbackPopupPanel;
    public GameObject endingPanel;

    [Header("--- Route Choice UI ---")]
    public Button doYoonRouteButton;
    public Button seoYeonRouteButton;

    [Header("--- Main Game UI ---")]
    public Image bgImage;
    public Image characterImage;
    public Image propImage;
    public TextMeshProUGUI scenarioText;
    public Button nextDialogueButton;
    public Transform choiceButtonContainer;
    public GameObject choiceButtonPrefab;

    [Header("--- Gage Stat UI ---")]
    public TextMeshProUGUI creditText;
    public TextMeshProUGUI balanceText;
    public TextMeshProUGUI mentalText;
    public TextMeshProUGUI favorabilityText;

    [Header("--- Wrong Reason Popup UI ---")]
    public GameObject choicePanel;
    public GameObject reasonArea;
    public TextMeshProUGUI wrongReasonText;
    public Button nextPageButton;
    public GameObject hintArea;
    public TextMeshProUGUI hintText;
    public Button closePopupButton;

    [Header("--- Ending UI ---")]
    public TextMeshProUGUI endingTitleText;
    public Button restartButton;

    [Header("Button UI")]
    public Button gameStartButton;
    public Button gameQuitButton;

    // 현재 턴의 문장 진행 상태 추적용
    List<string> currentLines;
    int currentLineIndex = 0;
    bool isShowingKnowledge = false;
    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        gameStartButton.onClick.AddListener(() => GameManager.Instance.ReturnToRouteSelect());
        doYoonRouteButton.onClick.AddListener(() => GameManager.Instance.SelectDoYoonRoute());
        seoYeonRouteButton.onClick.AddListener(() => GameManager.Instance.SelectSeoYeonRoute());
        nextPageButton.onClick.AddListener(ShowHintText);
        closePopupButton.onClick.AddListener(HideWrongFeedbackPopup);
        restartButton.onClick.AddListener(() => GameManager.Instance.ReturnToRouteSelect());
        nextDialogueButton.onClick.AddListener(OnClickNextDialogue);
    }

    public void ShowGameStartPanel()
    {
        gameStartPanel.SetActive(true);
        routeSelectPanel.SetActive(false);
        gamePanel.SetActive(false);
        feedbackPopupPanel.SetActive(false);
        endingPanel.SetActive(false);
    }

    public void ShowRouteSelectPanel()
    {
        gameStartPanel.SetActive(false);
        routeSelectPanel.SetActive(true);
        gamePanel.SetActive(false);
        feedbackPopupPanel.SetActive(false);
        endingPanel.SetActive(false);
    }

    public void ShowGamePanel()
    {
        gameStartPanel.SetActive(false);
        routeSelectPanel.SetActive(false);
        gamePanel.SetActive(true);
        feedbackPopupPanel.SetActive(false);
        endingPanel.SetActive(false);
    }

    public void UpdateTurnUI(TurnData data)
    {
        isShowingKnowledge = false; // 새 턴 시작 시 일반 대사 모드로 초기화

        if (data.bgImage != null)
        {
            bgImage.sprite = data.bgImage;
            bgImage.gameObject.SetActive(true);
        }

        if (data.characterSprite != null)
        {
            characterImage.sprite = data.characterSprite;
            characterImage.gameObject.SetActive(true);
        }
        else { characterImage.gameObject.SetActive(false); }

        if (propImage != null)
        {
            if (data.propSprite != null)
            {
                propImage.sprite = data.propSprite;
                propImage.gameObject.SetActive(true);
            }
            else { propImage.gameObject.SetActive(false); }
        }

        ClearChoiceButtons();
        if (data.choices != null && data.choices.Count > 0)
        {
            CreateChoiceButtons(data.choices);
        }
        choicePanel.SetActive(false);

        currentLines = data.scenarioLines;
        currentLineIndex = 0;

        if (currentLines != null && currentLines.Count > 0)
        {
            scenarioText.gameObject.SetActive(true);
            scenarioText.text = currentLines[0];
            nextDialogueButton.gameObject.SetActive(true);
        }
        else
        {
            scenarioText.gameObject.SetActive(false);
            nextDialogueButton.gameObject.SetActive(false);

            if (data.choices != null && data.choices.Count > 0)
                choicePanel.SetActive(true);
            else
                GameManager.Instance.NextTurn();
        }

        UpdateStatUI();
    }

    // 정답 후 '알아두기' 문장들을 시나리오 텍스트 창에서 이어서 재생
    public void PlayExtraLines(List<string> extraLines)
    {
        choicePanel.SetActive(false);
        ClearChoiceButtons();

        currentLines = extraLines;
        currentLineIndex = 0;

        scenarioText.gameObject.SetActive(true);
        scenarioText.text = currentLines[0];
        nextDialogueButton.gameObject.SetActive(true);
    }

    public void OnClickNextDialogue()
    {
        currentLineIndex++;

        if (currentLines != null && currentLineIndex < currentLines.Count)
        {
            scenarioText.text = currentLines[currentLineIndex];
        }
        else
        {
            nextDialogueButton.gameObject.SetActive(false);

            if (choiceButtonContainer.childCount > 0)
            {
                scenarioText.gameObject.SetActive(false); // 선택지 나올 때 텍스트 끄기
                choicePanel.SetActive(true);
            }
            else
            {
                GameManager.Instance.NextTurn();
            }
        }
    }

    public void UpdateStatUI()
    {
        if (GameManager.Instance == null) { return; }

        creditText.text = $"신용점수: {GameManager.Instance.creditScore}"; // 진행도
        balanceText.text = $"잔고: {GameManager.Instance.balance:N0}원"; // 
        mentalText.text = $"멘탈: {GameManager.Instance.mental}";
        favorabilityText.text = $"호감도: {GameManager.Instance.favorability}";
    }

    void CreateChoiceButtons(List<ChoiceData> choices)
    {
        foreach (ChoiceData choice in choices)
        {
            GameObject btnObj = Instantiate(choiceButtonPrefab, choiceButtonContainer);
            TextMeshProUGUI btnText = btnObj.GetComponentInChildren<TextMeshProUGUI>();

            if (btnText != null) { btnText.text = choice.choiceText; }

            Button btn = btnObj.GetComponent<Button>();
            if (btn != null)
            {
                ChoiceData localChoice = choice;
                btn.onClick.AddListener(() => GameManager.Instance.OnSelectChoice(localChoice));
            }
        }
    }

    void ClearChoiceButtons()
    {
        foreach (Transform child in choiceButtonContainer) { Destroy(child.gameObject); }
    }

    public void ShowWrongFeedbackPopup(string reason, string hint)
    {
        choicePanel.SetActive(false);

        wrongReasonText.text = $"<color=#FF5555><b>[위험 요소]</b></color>\n{reason}";
        hintText.text = $"<color=#FFDD55><b>[힌트]</b></color>\n{hint}";

        feedbackPopupPanel.SetActive(true);

        reasonArea.SetActive(true);
        hintArea.SetActive(false);

        nextPageButton.gameObject.SetActive(true);
    }

    public void ShowHintText()
    {
        hintArea.SetActive(true);
        reasonArea.SetActive(false);

        // 만약 '페이지 전환'처럼 오답 이유를 없애고 힌트만 보여주고 싶다면 아래 줄의 주석을 해제하세요.
        // if (reasonArea != null) reasonArea.SetActive(false);
    }

    public void HideWrongFeedbackPopup()
    {
        feedbackPopupPanel.SetActive(false);
        choicePanel.SetActive(true);
    }

    public void ShowEndingUI()
    {
        choicePanel.SetActive(false);
        endingPanel.SetActive(true);
        string routeName = GameManager.Instance.currentRoute != null ? GameManager.Instance.currentRoute.routeName : "";
        endingTitleText.text = $"TRUE ENDING\n\n<{routeName} 클리어!>";
    }
}