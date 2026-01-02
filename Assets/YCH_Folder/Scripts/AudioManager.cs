using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    [Header("Components")]
    public GameObject AudioSourcePrefab;
    public List<AudioData> AudioDatas;

    [Header("System")]
    public List<AudioSource> AudioSources;
    public static AudioManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    public void PlaySfx(string audioName, float volume)
    {
        AudioSource audioSource = Instantiate(AudioSourcePrefab).GetComponent<AudioSource>();
        UpdateAudioSourcesList();

        foreach(AudioData audioData in AudioDatas)
        {
            if(audioData.Clipname == audioName)
            {
                audioSource.clip = audioData.Clipfile;
                audioSource.volume = volume;
                audioSource.Play();
                Destroy(audioSource.gameObject, audioSource.clip.length);
                Invoke(nameof(UpdateAudioSourcesList), audioSource.clip.length);
            }
        }
    }

    public void StopAllSound()
    {
        UpdateAudioSourcesList();

        foreach (AudioSource audioSource in AudioSources)
        {
            audioSource.Stop();
            Destroy(audioSource.gameObject);
        }

        UpdateAudioSourcesList();
    }

    void UpdateAudioSourcesList()
    {
        AudioSources.Clear();

        foreach(AudioSource audioSource in GameObject.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
           AudioSources.Add(audioSource);
        }
    }       
}
