using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : Singleton<AudioManager>
{
    [Header("Audio Source")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Audio Data")]
    public AudioData titleAudioData;
    public AudioData homeAudioData;

    private AudioClip currentBGM;

    protected override bool Persistent => true;

    protected override void OnInitialize()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Boot 씬에서 타이틀 BGM 시작
        PlayData(titleAudioData);
    }

    protected override void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;

        base.OnDestroy();
    }

    // 씬별 기본 BGM
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        switch (scene.name)
        {
            case SceneNames.Title:
                PlayData(titleAudioData);
                break;

            case SceneNames.Home:
                PlayData(homeAudioData);
                break;
        }
    }

    private void PlayData(AudioData data)
    {
        if (data != null)
            PlayBGM(data.bgm);
    }

    // BGM 재생
    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (clip == null || bgmSource == null)
            return;

        // 같은 음악이 이미 재생 중이면 다시 시작하지 않음
        if (currentBGM == clip && bgmSource.isPlaying)
            return;

        currentBGM = clip;

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }

    // BGM 정지
    public void StopBGM()
    {
        if (bgmSource == null)
            return;

        bgmSource.Stop();
        bgmSource.clip = null;
        currentBGM = null;
    }

    // 효과음 재생
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    public void SetMasterVolume(float volume) => AudioListener.volume = Mathf.Clamp01(volume);

    public void SetBGMVolume(float volume)
    {
        if (bgmSource != null)
            bgmSource.volume = Mathf.Clamp01(volume);
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
            sfxSource.volume = Mathf.Clamp01(volume);
    }
}
