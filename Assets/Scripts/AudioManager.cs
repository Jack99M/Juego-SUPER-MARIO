using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Música")]
    public AudioClip groundMusic;
    public AudioClip undergroundMusic;
    public AudioClip underwaterMusic;
    public AudioClip castleMusic;
    public AudioClip starmanMusic;
    public AudioClip gameoverMusic;
    public AudioClip marioDeathMusic;
    public AudioClip stageClearMusic;
    public AudioClip warningMusic;
    public AudioClip worldClearMusic;

    [Header("SFX")]
    public AudioClip oneUpSFX;
    public AudioClip bowserFallsSFX;
    public AudioClip bowserFireSFX;
    public AudioClip breakBlockSFX;
    public AudioClip bumpSFX;
    public AudioClip coinSFX;
    public AudioClip fireballSFX;
    public AudioClip fireworksSFX;
    public AudioClip flagpoleSFX;
    public AudioClip jumpSmallSFX;
    public AudioClip jumpSuperSFX;
    public AudioClip kickSFX;
    public AudioClip pauseSFX;
    public AudioClip pipeSFX;
    public AudioClip powerupAppearsSFX;
    public AudioClip powerupSFX;
    public AudioClip stompSFX;
    public AudioClip vineSFX;
    public AudioClip swimSFX;

    [Header("Volumen")]
    [Range(0f, 1f)] public float musicVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume   = 1f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioClip   previousMusic;

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop        = true;
        musicSource.playOnAwake = false;
        musicSource.volume      = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.volume      = sfxVolume;
    }

    private void Start()
    {
        PlayMusic(groundMusic);
    }

    // ── Música ────────────────────────────────────────────────

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || (musicSource.clip == clip && musicSource.isPlaying)) return;
        musicSource.loop = true;
        musicSource.clip = clip;
        musicSource.Play();
    }

    /// Reproduce un clip de música sin loop (ej: stage clear, gameover).
    public void PlayMusicOneShot(AudioClip clip)
    {
        if (clip == null) return;
        musicSource.loop = false;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()   => musicSource.Stop();
    public void PauseMusic()  => musicSource.Pause();
    public void ResumeMusic() => musicSource.UnPause();

    /// Guarda la música actual y reproduce una temporal (ej: warning).
    public void PlayMusicTemporary(AudioClip clip)
    {
        previousMusic = musicSource.clip;
        PlayMusic(clip);
    }

    public void RestorePreviousMusic() => PlayMusic(previousMusic);

    // ── Volumen ───────────────────────────────────────────────

    public void SetMusicVolume(float v)
    {
        musicVolume        = Mathf.Clamp01(v);
        musicSource.volume = musicVolume;
    }

    public void SetSFXVolume(float v)
    {
        sfxVolume        = Mathf.Clamp01(v);
        sfxSource.volume = sfxVolume;
    }

    // ── SFX ───────────────────────────────────────────────────

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip, sfxVolume);
    }

    // Música de estado
    public void PlayGroundMusic()      => PlayMusic(groundMusic);
    public void PlayUndergroundMusic() => PlayMusic(undergroundMusic);
    public void PlayUnderwaterMusic()  => PlayMusic(underwaterMusic);
    public void PlayCastleMusic()      => PlayMusic(castleMusic);
    public void PlayStarman()          => PlayMusicTemporary(starmanMusic);
    public void PlayGameOver()         => PlayMusicOneShot(gameoverMusic);
    public void PlayMarioDeath()       { StopMusic(); PlayMusicOneShot(marioDeathMusic); }
    public void PlayDeath()            => PlayMarioDeath();
    public void PlayDamage()           => PlaySFX(pipeSFX);
    public void PlayStageClear()       => PlayMusicOneShot(stageClearMusic);
    public void PlayWorldClear()       => PlayMusicOneShot(worldClearMusic);
    public void PlayWarning()          => PlayMusicTemporary(warningMusic);

    // SFX
    public void PlayOneUp()           => PlaySFX(oneUpSFX);
    public void PlayBowserFalls()     => PlaySFX(bowserFallsSFX);
    public void PlayBowserFire()      => PlaySFX(bowserFireSFX);
    public void PlayBreakBlock()      => PlaySFX(breakBlockSFX);
    public void PlayBump()            => PlaySFX(bumpSFX);
    public void PlayCoin()            => PlaySFX(coinSFX);
    public void PlayFireball()        => PlaySFX(fireballSFX);
    public void PlayFireworks()       => PlaySFX(fireworksSFX);
    public void PlayFlagpole()        => PlaySFX(flagpoleSFX);
    public void PlayJumpSmall()       => PlaySFX(jumpSmallSFX);
    public void PlayJumpSuper()       => PlaySFX(jumpSuperSFX);
    public void PlayJump()            => PlaySFX(jumpSmallSFX);  // alias para compatibilidad
    public void PlayKick()            => PlaySFX(kickSFX);
    public void PlayPause()           => PlaySFX(pauseSFX);
    public void PlayPipe()            => PlaySFX(pipeSFX);
    public void PlayPowerupAppears()  => PlaySFX(powerupAppearsSFX);
    public void PlayPowerup()         => PlaySFX(powerupSFX);
    public void PlayStomp()           => PlaySFX(stompSFX);
    public void PlayVine()            => PlaySFX(vineSFX);
    public void PlaySwim()            => PlaySFX(swimSFX);

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
