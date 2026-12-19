using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
[SerializeField] AudioSource soundFXObject;
public static SoundFXManager instance;
private HashSet<AudioClip> audioPlaying = new HashSet<AudioClip>();

void Awake()
{
        if (!instance)
        {
            instance = this;
        }
}
public void PlaySoundEffect(AudioClip[] audioClip, Transform spawnTransform, float volume, float pitch = 1f, bool allowMultipleSoundFX = false)
{
    bool allowedForPlay = true;
    foreach(AudioClip clip in audioClip)
    {
            if (audioPlaying.Contains(clip) && !allowMultipleSoundFX)
            {
                allowedForPlay = false;
            }
    }
    if (allowedForPlay)
    {
        foreach(AudioClip clip in audioClip)
        {
            audioPlaying.Add(clip);
        }
        AudioClip soundEffect = audioClip[Random.Range(0, audioClip.Length)];
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = soundEffect;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.Play();
        float clipLength = audioSource.clip.length;
        StartCoroutine(FinishAudio(clipLength, audioClip, audioSource.gameObject));
    }
}
private IEnumerator FinishAudio(float duration, AudioClip[] audioClip, GameObject playingAudio)
{
        yield return new WaitForSeconds(duration);
        foreach(AudioClip clip in audioClip)
        {
            audioPlaying.Remove(clip);
        }
        Destroy(playingAudio);
}
}
