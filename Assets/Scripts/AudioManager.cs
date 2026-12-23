using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("--- 오디오 소스 ---")]
    public AudioSource bgmSource;       // 배경음악용 (Loop 체크)
    public AudioSource sfxSource;       // 일반 버튼/정답/오답 효과음용
    public AudioSource typingSource;    // 타이핑 연타 전용 (Loop 체크)

    [Header("--- 버튼별 효과음 클립 ---")]
    public AudioClip defaultClickSfx;   // 일반 버튼 / 다음 페이지 / 다음 대사
    public AudioClip correctChoiceSfx;  // 정답 선택지 효과음
    public AudioClip wrongChoiceSfx;    // 오답 선택지 효과음
    public AudioClip typingSfx;         // 타이핑 연타 효과음 (SFX_typing)

    [Header("--- 기본 배경음악 ---")]
    public AudioClip titleBgm;          // 타이틀 & 루트 선택 창 BGM

    [Header("--- 현재 볼륨 (0.0 ~ 1.0) ---")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float bgmVolume = 0.6f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    const string MASTER_KEY = "MasterVolume";
    const string BGM_KEY = "BgmVolume";
    const string SFX_KEY = "SfxVolume";

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }

        masterVolume = PlayerPrefs.GetFloat(MASTER_KEY, masterVolume);
        bgmVolume = PlayerPrefs.GetFloat(BGM_KEY, bgmVolume);
        sfxVolume = PlayerPrefs.GetFloat(SFX_KEY, sfxVolume);
        ApplyVolumes();
    }

    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MASTER_KEY, masterVolume);
        ApplyVolumes();
    }

    public void SetBgmVolume(float value)
    {
        bgmVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(BGM_KEY, bgmVolume);
        ApplyVolumes();
    }

    public void SetSfxVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SFX_KEY, sfxVolume);
        ApplyVolumes();
    }

    void ApplyVolumes()
    {
        bgmSource.volume = masterVolume * bgmVolume;

        sfxSource.volume = masterVolume * sfxVolume;

        typingSource.volume = masterVolume * sfxVolume * 0.6f;
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null) { return; }
        if (bgmSource.clip == clip && bgmSource.isPlaying) { return; }

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlayDefaultClick() => PlaySFX(defaultClickSfx);
    public void PlayCorrect() => PlaySFX(correctChoiceSfx);
    public void PlayWrong() => PlaySFX(wrongChoiceSfx);

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void StartTypingLoop()
    {
        if (typingSource != null && typingSfx != null && !typingSource.isPlaying)
        {
            typingSource.clip = typingSfx;
            typingSource.loop = true;
            typingSource.Play();
        }
    }

    public void StopTypingLoop()
    {
        if (typingSource != null && typingSource.isPlaying)
        {
            typingSource.Stop();
        }
    }
}