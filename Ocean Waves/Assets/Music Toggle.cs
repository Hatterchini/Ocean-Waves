using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class MusicToggle : MonoBehaviour
{

    public string songname;
    public GameObject dialogueBox;
    public AppearingandGone songtitle;
    public TextMeshProUGUI textComponent;
    public float textSpeed;
    private bool triggeractive = false;
    private bool dialogueactive = false;
    public bool Goneaftertalk;
    public bool Dostuffaftertalk;

    public AudioSource Music;
    AppearingandGone musicTitle;
    // Start is called before the first frame update\
    public void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            Debug.Log(gameObject.name + "Trigger entered by: " + other.name);
            songtitle.homosexual(songname);
            Music.Play();
            triggeractive = true;
        }
    }
    public void OnTriggerExit(Collider other)
    {

        //As above, so below, this time on exit
        if (other.CompareTag("Player"))
        {
            Debug.Log(gameObject.name + "Trigger exited by: " + other.name);
            triggeractive = false;
            Music.Stop();
        }
  
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
