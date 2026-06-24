using UnityEngine;

public class SoundManager : MonoBehaviour
{
    AudioSource audioSource;
    private bool isRolling = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartRollSound();
        }
    }

    public void StartRollSound()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.loop = true; // 回転音ならループ推奨
            audioSource.Play();
            isRolling = true;
        }
    }

    public void StopRollSound()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
            isRolling = false;
        }
    }
}