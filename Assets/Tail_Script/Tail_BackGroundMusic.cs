using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_BackGroundMusic : MonoBehaviour
{

    AudioSource audioSource;

    public AudioClip BackGround_Main1;
    public AudioClip BackGround_Main2;
    public AudioClip BackGround_Battle1;
    public AudioClip BackGround_Battle2;
    public AudioClip BackGround_Boss1;
    public AudioClip BackGround_Story1;


    bool nowPlaying;
    bool PlayReady;

    //private void Awake()
    //{
    //    audioSource = GetComponent<AudioSource>();
    //}
    public void PlaySound(string action)
    {
        PlayReady = true;
        switch (action)
        {
            case "MAIN1":
                audioSource.clip = BackGround_Main1;
                break;
            case "MAIN2":
                audioSource.clip = BackGround_Main2;
                break;
            case "BATTLE1":
                audioSource.clip = BackGround_Battle1;
                break;
            case "BATTLE2":
                audioSource.clip = BackGround_Battle2;
                break;
            case "BOSS1":
                audioSource.clip = BackGround_Boss1;
                break;
            case "STORY1":
                audioSource.clip = BackGround_Story1;
                break;
        }
    }

    void Awake()
    {
        //if (audio.isPlaying) return; //배경음악이 재생되고 있다면 패스
        audioSource = this.GetComponent<AudioSource>();

    }

    void Update()
    {
        if (!audioSource.isPlaying && PlayReady)
        {
            PlayReady = false;
            audioSource.Play();
            StartCoroutine(SoundControl());
        }
        //DontDestroyOnLoad(audio);
    }

    IEnumerator SoundControl()
    {
        audioSource.volume = 0;
        yield return new WaitForSeconds(0.5f);
        audioSource.Play();
        for (int i = 0; i < 250; i++)
        {
            audioSource.volume = i * 0.0015f;
            yield return new WaitForSeconds(0.02f);
        }
        for (int i = 0; i < 150; i++)
        {
            audioSource.volume -= 0.0015f;
            yield return new WaitForSeconds(0.02f);
        }
        yield break;
    }
}