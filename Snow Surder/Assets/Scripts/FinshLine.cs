using UnityEngine;
using UnityEngine.SceneManagement;

public class FinshLine : MonoBehaviour
{

    [SerializeField] float restartDelay = 1f;
    [SerializeField] ParticleSystem finishParticles;
    void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Player");
        if(collision.gameObject.layer == layerIndex)
        {
            finishParticles.Play();
            print("The player has won");
            Invoke("ReloadScene", restartDelay);
            
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(0);
    }
}

    
