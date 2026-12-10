using UnityEngine;
using UnityEngine.Audio;

[System.Serializable] //anotación para que la clase sea visible en el inspector
public class Sound
{
    public string audioName;
    public AudioClip clip;
    public AudioMixerGroup mixer;

    [Range(0, 1)]
    public float volume;

    [Range(-3, 3)]
    public float pitch;

    public bool loop;
    public bool playOnAwake;

    [HideInInspector]
    public AudioSource audioSource;

    public void SetupAudioSource(AudioSource source)
    {
        audioSource = source;
        audioSource.outputAudioMixerGroup = mixer;
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.loop = loop;
        audioSource.playOnAwake = playOnAwake;
    }
}
