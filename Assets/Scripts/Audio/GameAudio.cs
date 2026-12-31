// If this scripts generated the following error:
// The type or namespace name 'FMODUnity' could not be found (are you missing a using directive or an assembly reference?)
// That means that you don't have FMOD installed properly on your machine. Look at section 5 of README.md
using FMODUnity;
using UnityEngine;
using RESULT = FMOD.RESULT;
using EventInstance = FMOD.Studio.EventInstance;
using VCA = FMOD.Studio.VCA;
using STOP_MODE = FMOD.Studio.STOP_MODE;

/// <summary>
/// Handles all sounds in the game.
/// </summary>
public static class GameAudio
{
    // Currently playing music
    private static EventInstance musicInstance;
    private static bool hasMusic;
    private static bool initialized;


    // INITIALIZATION
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        initialized = false;
        hasMusic = false;
        musicInstance = default;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (initialized) return;

        initialized = true;
        SettingsService.Instance.Changed += OnSettingsChanged;
        ApplySettings(SettingsService.Instance.Current);
    }

    private static void OnSettingsChanged(GameSettings settings, bool isPreview)
    {
        ApplySettings(settings);
    }

    private static void ApplySettings(GameSettings settings)
    {
        if (settings == null) return;

        SetVolumes(
            settings.masterVolume,
            settings.musicVolume,
            settings.sfxVolume
        );
    }

    // ONE-SHOT SOUND EFFECTS
    public static void Play(EventReference sound, Vector3 position)
    {
        if (sound.IsNull) return;
        RuntimeManager.PlayOneShot(sound, position);
    }

    // ATTACHED SOUND EFFECTS
    public static void PlayAttached(EventReference sound, GameObject target)
    {
        if (sound.IsNull || target == null) return;
        RuntimeManager.PlayOneShotAttached(sound, target);
    }

    // MUSIC
    public static void SetMusic(EventReference music)
    {
        if (music.IsNull) return;

        // Stop previous music with fade-out
        if (hasMusic && musicInstance.isValid())
        {
            musicInstance.stop(STOP_MODE.ALLOWFADEOUT);
            musicInstance.release();
            hasMusic = false;
        }

        // Create new music instance
        musicInstance = RuntimeManager.CreateInstance(music);


        if (!musicInstance.isValid())
        {
            Debug.LogError("FMOD: Failed to create music instance.");
            return;
        }

        RESULT result = musicInstance.start();

        if (result != RESULT.OK)
        {
            Debug.LogError("FMOD: Failed to start music: " + result);
            musicInstance.release();
            hasMusic = false;
            return;
        }

        hasMusic = true;
    }

    public static void StopMusic()
    {
        if (!hasMusic) return;

        if (musicInstance.isValid())
        {
            musicInstance.stop(STOP_MODE.ALLOWFADEOUT);
            musicInstance.release();
        }

        hasMusic = false;
    }

    // VOLUME CONTROL

    public static void SetVolumes(float master, float music, float sfx)
    {
        SetVcaVolume("vca:/Master", master);
        SetVcaVolume("vca:/Music", music);
        SetVcaVolume("vca:/SFX", sfx);
    }

    private static void SetVcaVolume(string path, float volume)
    {
        volume = Mathf.Clamp01(volume);

        RESULT result = RuntimeManager.StudioSystem.getVCA(path, out VCA vca);

        if (result != RESULT.OK)
        {
            Debug.LogWarning("FMOD: Could not find VCA: " + path);
            return;
        }

        result = vca.setVolume(volume);

        if (result != RESULT.OK)
        {
            Debug.LogWarning("FMOD: Could not set VCA volume: " + path);
        }
    }


    // CLEANUP

    public static void Shutdown()
    {
        if (initialized)
        {
            SettingsService.Instance.Changed -= OnSettingsChanged;
            initialized = false;
        }

        StopMusic();
    }
}