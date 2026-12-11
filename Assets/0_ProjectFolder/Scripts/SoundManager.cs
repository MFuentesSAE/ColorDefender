using UnityEngine;
using DG.Tweening;


public class SoundManager : MonoBehaviour
{
    public Sound[] soundList;

    private bool initialized;

    private void Start()
    {
        if (initialized)
        {
            return;
        }

        Initialize();
    }

    public void Initialize()
    {
        for (int i = 0; i < soundList.Length; i++)
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            soundList[i].SetupAudioSource(audioSource);

            if (soundList[i].playOnAwake)
            {
                audioSource.Play();
            }
        }

        initialized = true;
    }

    private Sound FindSound(string name)
    {
        for (int i = 0; i < soundList.Length; i++)
        {
            if (soundList[i].audioName == name)
            {
                return soundList[i];
            }
        }

        Debug.LogWarning($"<color=yellow>the sound with {name} desn't exists</color>");
        return null;
    }

    public void PlaySound(string name)
    {
        Sound sound = FindSound(name);

        if(sound == null)
        {
            return;
        }

        sound.audioSource.Play();
    }

    public void PlayRandomPitch(string name, float minPitch = 1, float maxPitch = 1.25f)
    {
        Sound sound = FindSound(name);

        if (sound == null)
        {
            return;
        }

        sound.audioSource.pitch = Random.Range(minPitch, maxPitch);
        sound.audioSource.Play();
    }

    public void PauseSound(string name)
    {
        Sound sound = FindSound(name);

        if (sound == null)
        {
            return;
        }

        sound.audioSource.Pause();
    }
    
    public void StopSound(string name)
    {
        Sound sound = FindSound(name);

        if (sound == null)
        {
            return;
        }

        sound.audioSource.Stop();
    }

    public void FadeSoundIn(string name, float fadeTime = 0.25f)
    {
        Sound sound = FindSound(name);

        if (sound == null)
        {
            return;
        }

        sound.audioSource.volume = 0;
        sound.audioSource.Play();
        sound.audioSource.DOFade(sound.volume, fadeTime);
    }

    public void FadeSoundOut(string name, float fadeTime = 0.25f)
    {
        Sound sound = FindSound(name);

        if (sound == null)
        {
            return;
        }

        sound.audioSource.DOFade(0, fadeTime)
            .OnComplete(sound.audioSource.Stop);
    }

    public void PlayRandomSound(bool randomPitch = false, float minPitch = 1, float maxPitch = 1.25f)
    {
        int random = Random.Range(0, soundList.Length);
        Sound sound = soundList[random];

        if(sound == null)
        {
            return;
        }

        if (randomPitch)
        {
            PlayRandomPitch(sound.audioName, minPitch, maxPitch);
            return;
        }
        
        PlaySound(sound.audioName);
    }
}
