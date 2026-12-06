using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public List<TrackClass> Tracklist;
    public Dictionary<string, TrackClass> trackDictionary = new Dictionary<string, TrackClass>();
    public AudioSource audioSource;
    [SerializeField] private float pitchVariance = 0.15f;
    private string currentTrack = "Base";
    [SerializeField] private Slider volumeSlider;

    public void OnEnable()
    {
        if(audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        foreach(TrackClass track in Tracklist)
        {
            trackDictionary.Add(track.name, track);
        }

        PlayAudio("Base", false);
    }

    public void PlayAudio(string trackName, bool altpitch)
    {

        Debug.Log("attempting to player: " + trackName);
        if(trackDictionary.ContainsKey(trackName))
        {
            if(trackName == currentTrack && trackDictionary[trackName].TrackOverride == true)
            {
                Debug.Log("already playing current track");
                return;
            }

            AlterSoundPitch(altpitch);
            Debug.Log(trackName + " was played");
            audioSource.PlayOneShot(trackDictionary[trackName].audioClip);
            audioSource.pitch = 1f;

            if(trackDictionary[trackName].TrackOverride == true)
            {
                currentTrack = trackName;
            }
        }
        else
        {
            Debug.Log(trackName + " was not found");
        }
    }

    public IEnumerator OverrideAudio(string trackName, bool altpitch, float fadeTime)
    {
        if(trackName != currentTrack)
        {
            
            float startVolume = audioSource.volume;

            while (audioSource.volume > 0)
            {
                audioSource.volume -= startVolume * Time.deltaTime / fadeTime;
                yield return null; // Wait for the next frame
            }

            audioSource.Stop();
            PlayAudio(trackName, altpitch);
            audioSource.volume = startVolume; // Reset volume for next time if needed

            if(trackDictionary[trackName].TrackOverride == true)
            {
                currentTrack = trackName;
            }

        }
    }

    private void AlterSoundPitch(bool altpitch)
    {
        if(altpitch == true)
        {
            float randomPitch = Random.Range(1f - pitchVariance, 1f + pitchVariance);
            audioSource.pitch = randomPitch;
        }
        else
        {
            audioSource.pitch = 1f;
        }
        
    }

    public void EditVolume()
    {
        audioSource.volume = volumeSlider.value;
    }
}

[System.Serializable]
public class TrackClass
{
    public string name;
    public AudioClip audioClip;
    public bool TrackOverride;
}
