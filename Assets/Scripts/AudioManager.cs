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

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    // 배경음악 재생 (이미 같은 곡이 나오고 있으면 처음부터 다시 틀지 않음)
    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null) { return; }
        if (bgmSource.clip == clip && bgmSource.isPlaying) { return; }

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // 효과음 재생 헬퍼 함수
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

    // 타이핑 루프 시작
    public void StartTypingLoop()
    {
        if (typingSource != null && typingSfx != null && !typingSource.isPlaying)
        {
            typingSource.clip = typingSfx;
            typingSource.loop = true;
            typingSource.Play();
        }
    }

    // 타이핑 루프 정지
    public void StopTypingLoop()
    {
        if (typingSource != null && typingSource.isPlaying)
        {
            typingSource.Stop();
        }
    }
}