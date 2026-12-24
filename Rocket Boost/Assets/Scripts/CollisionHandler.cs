using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] AudioClip successSFX;
    [SerializeField] AudioClip crashSFX;

    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;

   
    AudioSource audioSource;

    bool isControllable = true;
    bool isCollidable = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }


    void Update()
    {
        RespondToDebugKeys();
    }


    void RespondToDebugKeys()
    {
        // if(Keyboard.current.lKey.isPressed)
        if(Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }
        // else if(Keyboard.current.cKey.wasPressedThisFrame))
        else if(Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable;
        }

        
    }

    void OnCollisionEnter(Collision other)
    {

        if(!isControllable || !isCollidable){
            return;
        }


        switch(other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Ready to fly");
                
                break;

            case "Finish":
                Debug.Log("You are done");
            
                StartSucessSequence();
                break;

            case "Fuel":
                Debug.Log("I am not in this game");
                break;

            default:
                
                StartCrashSequence();

                Debug.Log("You crashed dummy");
                break;
        }
    }

    void StartSucessSequence()
    {
        successParticles.Play();
        isControllable = false;
        audioSource.Stop();
        
        audioSource.PlayOneShot(successSFX);
        // todo add sfx and particles
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", 2f);
    }

    void StartCrashSequence()
    {
        crashParticles.Play();
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(crashSFX);
        
        // todo add sfx and particles
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", 2f);
    }

    void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentScene + 1;

        if(nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene = 0;
        }
        SceneManager.LoadScene(nextScene);
    }

    void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}
