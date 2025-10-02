using System;
using System.Collections;
using UnityEngine;

public class RobotController : MonoBehaviour
{
    private Animator animator;
    private AudioSource audioSource;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    /// <summary>
    /// Play speech: trigger talk animation, play audio clip, and call onComplete after finished.
    /// </summary>
    public void Speak(string text, AudioClip clip, Action onComplete)
    {
        Debug.Log("RobotController: Speak() -> " + text);

        if (animator != null)
        {
            animator.SetTrigger("TalkTrigger");
        }

        if (clip != null)
        {
            StartCoroutine(PlayClipAndCallback(clip, onComplete));
        }
        else
        {
            StartCoroutine(WaitAndCallback(3f, onComplete)); // fallback if no audio
        }
    }

    private IEnumerator PlayClipAndCallback(AudioClip clip, Action onComplete)
    {
        audioSource.clip = clip;
        audioSource.Play();

        // Wait until the clip is done
        while (audioSource.isPlaying)
        {
            yield return null;
        }

        onComplete?.Invoke();
    }

    private IEnumerator WaitAndCallback(float seconds, Action onComplete)
    {
        yield return new WaitForSeconds(seconds);
        onComplete?.Invoke();
    }
}