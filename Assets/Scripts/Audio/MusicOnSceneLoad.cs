using UnityEngine;
using FMODUnity;

public class MusicOnSceneLoad : MonoBehaviour
{
    [SerializeField] private EventReference musicEvent;

    private void Start()
    {
        GameAudio.SetMusic(musicEvent);
    }

    private void OnDestroy()
    {
        GameAudio.StopMusic();
    }
}
