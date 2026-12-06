using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public AudioClip PuckCollision;
    public AudioClip GoalPlayer;
    public AudioClip GoalAI;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayPuckCollision()
    {
        audioSource.PlayOneShot(PuckCollision);
    }

    public void PlayGoalPlayer()
    {
        audioSource.PlayOneShot(GoalPlayer);
    }

    public void PlayGoalAI()
    {
        audioSource.PlayOneShot(GoalAI);
    }
}