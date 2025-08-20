using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tail_AudioController : MonoBehaviour
{
    AudioSource audioSource;

    public AudioClip Audio_Bullet1;
    public AudioClip Audio_Bullet2;
    public AudioClip Audio_BulletAttack1;
    public AudioClip Audio_BulletAttack2;
    public AudioClip Audio_TailAttack1;
    public AudioClip Audio_TailAttack2;
    public AudioClip Audio_Start;
    public AudioClip Audio_Clear;



    //Scene0
    public AudioClip Audio_Typing;
    public AudioClip Audio_StartGame;
    public AudioClip Audio_MainUIClick;
    public AudioClip Audio_MainUIMove;
    public AudioClip Audio_MainUIEnter;
    public AudioClip Audio_BackButton;

    //Scene0
    public AudioClip Audio_TextClick;
    public AudioClip Audio_ShootingStar;








    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    public void PlaySound(string action)
    {
        switch (action)
        {
            case "BULLET1":
                audioSource.clip = Audio_Bullet1;
                break;
            case "BULLET2":
                audioSource.clip = Audio_Bullet2;
                break;
            case "BULLETATTACK1":
                audioSource.clip = Audio_BulletAttack1;
                break;
            case "BULLETATTACK2":
                audioSource.clip = Audio_BulletAttack2;
                break;
            case "TAILATTACK1":
                audioSource.clip = Audio_TailAttack1;
                break;
            case "TAILATTACK2":
                audioSource.clip = Audio_TailAttack2;
                break;
            case "START":
                audioSource.clip = Audio_Start;
                break;
            case "CLEAR":
                audioSource.clip = Audio_Clear;
                break;


            //Scene0
            case "TYPING":
                audioSource.clip = Audio_Typing;
                break;
            case "STARTGAME":
                audioSource.clip = Audio_StartGame;
                break;
            case "MAINUICLICK":
                audioSource.clip = Audio_MainUIClick;
                break;
            case "MAINUIMOVE":
                audioSource.clip = Audio_MainUIMove;
                break;
            case "MAINUIENTER":
                audioSource.clip = Audio_MainUIEnter;
                break;
            case "BACKBUTTON":
                audioSource.clip = Audio_BackButton;
                break;

            //Story
            case "TEXTCLICK":
                audioSource.clip = Audio_TextClick;
                break;
            case "SHOOTINGSTAR":
                audioSource.clip = Audio_ShootingStar;
                break;

        }
        audioSource.Play();

    }
}
