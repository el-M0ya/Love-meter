using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private AudioSource audioSource;
    public static AudioManager Instance {get; private set;}
    void Awake()
    {
        if (Instance == null)   Instance = this;
        
        else     UnityEngine.Debug.LogError("Mas de un AudioManager");  
    }
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Play_Audio(AudioClip audio)
    {
        audioSource.PlayOneShot(audio);
    }

    
}
