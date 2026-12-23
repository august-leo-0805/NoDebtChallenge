using System.Collections.Generic;
using System.Collections;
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
    public GameObject choicePanel;
    public GameObject statPanel;
    public GameObject feedbackPopupPanel;
    public GameObject endingPanel;
    public GameObject soundSettingPanel;

    [Header("--- Main Game UI ---")]
    public Image bgImage;
    public Image characterImage;
    public Image propImage;
    public TextMeshProUGUI scenarioText;
    public GameObject scenarioPanel;
    public Transform choiceButtonContainer;
    public GameObject choiceButtonPrefab;

    [Header("--- Text Typing ---")]
    public float typingSpeed = 0.04f;
    Coroutine typingCoroutine;
    bool isTyping = false;

    [Header("--- Gage Stat UI ---")]
    public TextMeshProUGUI creditText;
    public TextMeshProUGUI balanceText;
    public TextMeshProUGUI mentalText;
    public TextMeshProUGUI favorabilityText;

    [Header("--- Wrong Reason Popup UI ---")]
    public GameObject reasonArea;
    public TextMeshProUGUI wrongReasonText;
    public GameObject hintArea;
    public TextMeshProUGUI hintText;

    [Header("--- Ending UI ---")]
    public TextMeshProUGUI endingTitleText;

    [Header("--- Sound Setting UI ---")]
    public Button openSoundSettingButton;
    public Button closeSoundSettingButton;
    public Slider masterVolumeSlider;
    public Slider bgmVolumeSlider;
    public Slider sfxVolumeSlider;

    [Header("Button UI")]
    public Button gameStartButton;
    public Button doYoonRouteButton;
    public Button seoYeonRouteButton;
    public Button nextDialogueButton;
    public Button nextPageButton;
    public Button closePopupButton;
    public Button goTitleButton;
    public Button goSelectButton;
    public Button restartButton;
    public Button gameQuitButton;

    [Header("Turn Data")]
    TurnData currentTurnData;
    List<string> currentLines;
    int currentLineIndex = 0;

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        gameStartButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); GameManager.Instance.ReturnToRouteSelect(); });
        doYoonRouteButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); GameManager.Instance.SelectDoYoonRoute(); });
        seoYeonRouteButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); GameManager.Instance.SelectSeoYeonRoute(); });
        nextDialogueButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); OnClickNextDialogue(); });
        nextPageButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); ShowHintText(); });
        closePopupButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); HideWrongFeedbackPopup(); });
        goTitleButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); GameManager.Instance.ReturnToGameStart(); });
        goSelectButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); GameManager.Instance.ReturnToRouteSelect(); });
        restartButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); GameManager.Instance.ReStart(); });
        gameQuitButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); GameManager.Instance.GameQuit(); });
        openSoundSettingButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); ToggleSoundSettingPanel(); });
        closeSoundSettingButton.onClick.AddListener(() => { AudioManager.Instance.PlayDefaultClick(); soundSettingPanel.SetActive(false); openSoundSettingButton.gameObject.SetActive(true); });

        masterVolumeSlider.value = AudioManager.Instance.masterVolume;
        masterVolumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetMasterVolume);
        bgmVolumeSlider.value = AudioManager.Instance.bgmVolume;
        bgmVolumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetBgmVolume);
        sfxVolumeSlider.value = AudioManager.Instance.sfxVolume;
        sfxVolumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetSfxVolume);

        soundSettingPanel.SetActive(false);
    }

    public void ShowGameStartPanel()
    {
        StopTypingSafe();
        gameStartPanel.SetActive(true);
        routeSelectPanel.SetActive(false);
        gamePanel.SetActive(false);
        feedbackPopupPanel.SetActive(false);
        endingPanel.SetActive(false);
    }

    public void ShowRouteSelectPanel()
    {
        StopTypingSafe();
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
        statPanel.SetActive(true);
        feedbackPopupPanel.SetActive(false);
        endingPanel.SetActive(false);
    }

    public void UpdateTurnUI(TurnData data)
    {
        currentTurnData = data;

        if (data.turnBgm != null && AudioManager.Instance != null) { AudioManager.Instance.PlayBGM(data.turnBgm); }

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
            scenarioPanel.SetActive(true);
            scenarioText.gameObject.SetActive(true);
            ShowLineWithTyping(currentLines[0]);
            UpdateVisualsForLine(0); // 0번 인덱스에 맞춰 배경·캐릭터·프랍 출력
            nextDialogueButton.gameObject.SetActive(true);
        }
        else
        {
            StopTypingSafe();
            scenarioPanel.SetActive(false);
            scenarioText.gameObject.SetActive(false);
            nextDialogueButton.gameObject.SetActive(false);
            UpdateVisualsForLine(0);

            if (data.choices != null && data.choices.Count > 0)
                choicePanel.SetActive(true);
            else
                GameManager.Instance.NextTurn();
        }

        UpdateStatUI();
    }

    // 인덱스에 맞춰 배경, 캐릭터, 프랍 스프라이트를 동시 갱신
    void UpdateVisualsForLine(int index)
    {
        if (currentTurnData == null) return;

        // 1. 배경 스프라이트 갱신 (비어있는 인덱스는 이전 배경 유지)
        if (bgImage != null)
        {
            if (currentTurnData.bgImage != null && index < currentTurnData.bgImage.Count && currentTurnData.bgImage[index] != null)
            {
                bgImage.sprite = currentTurnData.bgImage[index];
                bgImage.gameObject.SetActive(true);
            }
            else if (index == 0)
            {
                bgImage.gameObject.SetActive(false);
            }
        }

        // 2. 캐릭터 스프라이트 갱신
        if (characterImage != null)
        {
            if (currentTurnData.characterSprite != null && index < currentTurnData.characterSprite.Count && currentTurnData.characterSprite[index] != null)
            {
                characterImage.sprite = currentTurnData.characterSprite[index];
                characterImage.gameObject.SetActive(true);
            }
            else
            {
                characterImage.gameObject.SetActive(false);
            }
        }

        // 3. 프랍 스프라이트 갱신
        if (propImage != null)
        {
            if (currentTurnData.propSprite != null && index < currentTurnData.propSprite.Count && currentTurnData.propSprite[index] != null)
            {
                propImage.sprite = currentTurnData.propSprite[index];
                propImage.gameObject.SetActive(true);
            }
            else
            {
                propImage.gameObject.SetActive(false);
            }
        }

        if (currentTurnData.lineStatChanges != null && index < currentTurnData.lineStatChanges.Count)
        {
            GameManager.Instance.ApplyLineStatChange(currentTurnData.lineStatChanges[index]);
        }

    }

    // 정답 후 '추가 텍스트(aftermathLines)' 재생
    public void PlayExtraLines(List<string> extraLines)
    {
        choicePanel.SetActive(false);
        ClearChoiceButtons();

        currentLines = extraLines;
        currentLineIndex = 0;

        scenarioPanel.SetActive(true);
        scenarioText.gameObject.SetActive(true);
        ShowLineWithTyping(currentLines[0]);
        nextDialogueButton.gameObject.SetActive(true);
    }

    public void OnClickNextDialogue()
    {
        if (isTyping)
        {
            StopTypingSafe();
            scenarioText.ForceMeshUpdate();
            scenarioText.maxVisibleCharacters = scenarioText.textInfo.characterCount;
            return;
        }

        currentLineIndex++;

        if (currentLines != null && currentLineIndex < currentLines.Count)
        {
            ShowLineWithTyping(currentLines[currentLineIndex]);

            if (choiceButtonContainer.childCount > 0 || (currentTurnData != null && (currentTurnData.choices == null || currentTurnData.choices.Count == 0)))
            {
                UpdateVisualsForLine(currentLineIndex);
            }
        }
        else
        {
            nextDialogueButton.gameObject.SetActive(false);

            if (choiceButtonContainer.childCount > 0)
            {
                scenarioText.gameObject.SetActive(false);
                scenarioPanel.SetActive(true);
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

        creditText.text = $"신용점수: {GameManager.Instance.creditScore}";
        balanceText.text = $"잔고: {GameManager.Instance.balance:N0}원";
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
    }

    public void HideWrongFeedbackPopup()
    {
        feedbackPopupPanel.SetActive(false);
        choicePanel.SetActive(true);
    }

    public void ShowEndingUI()
    {
        StopTypingSafe();
        choicePanel.SetActive(false);
        statPanel.SetActive(false);
        scenarioPanel.SetActive(false);
        scenarioText.gameObject.SetActive(false);
        endingPanel.SetActive(true);
        string routeName = GameManager.Instance.currentRoute != null ? GameManager.Instance.currentRoute.routeName : "";
        endingTitleText.text = $"TRUE ENDING\n<{routeName} 클리어!>";
    }

    public void ToggleSoundSettingPanel()
    {
        bool isOpen = !soundSettingPanel.activeSelf;
        soundSettingPanel.SetActive(isOpen);
        openSoundSettingButton.gameObject.SetActive(!isOpen);
    }

    #region Text Typing
    // 문장을 타이핑 효과와 함께 출력하는 함수
    void ShowLineWithTyping(string line)
    {
        StopTypingSafe();
        typingCoroutine = StartCoroutine(TypeTextRoutine(line));
    }

    // 코루틴과 타이핑 사운드를 동시에 안전하게 정지
    void StopTypingSafe()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopTypingLoop();
        }
        isTyping = false;
    }

    IEnumerator TypeTextRoutine(string line)
    {
        isTyping = true;
        scenarioText.text = line;
        scenarioText.maxVisibleCharacters = 0;

        scenarioText.ForceMeshUpdate();
        int totalVisibleCharacters = scenarioText.textInfo.characterCount;

        // 타이핑 시작 시 연타 루프 재생
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StartTypingLoop();
        }

        for (int i = 1; i <= totalVisibleCharacters; i++)
        {
            scenarioText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(typingSpeed);
        }

        // 타이핑 완료 시 연타 루프 정지
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopTypingLoop();
        }

        isTyping = false;
        typingCoroutine = null;
    }
    #endregion
}