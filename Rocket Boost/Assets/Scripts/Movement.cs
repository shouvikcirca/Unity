using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;

    [SerializeField] AudioClip mainEngineSFX;

     [SerializeField] ParticleSystem mainEngineParticles;

     [SerializeField] ParticleSystem leftThrustParticles;
    [SerializeField] ParticleSystem rightThrustParticles;



    Rigidbody rb;
    AudioSource audioSource;

    private void Start()
    {   
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }

    private void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();

    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }


    }

    private void StartThrusting()
    {
        // leftThrustParticles.Play();
        // rightThrustParticles.Play();
        rb.AddRelativeForce(Vector3.up * 1000 * Time.fixedDeltaTime);
        if (!audioSource.isPlaying)
        {
            // audioSource.Play();
            audioSource.PlayOneShot(mainEngineSFX); // mainEngine is the audio clip variable name
        }
        if (!mainEngineParticles.isPlaying)
        {
            mainEngineParticles.Play();
        }
    }


    private void StopThrusting()
    {
        mainEngineParticles.Stop();
        // leftThrustParticles.Stop();
        // rightThrustParticles.Stop();
        audioSource.Stop();
    }

    

    private void ProcessRotation()
    {
        rb.freezeRotation = true;
        float rotationInput = rotation.ReadValue<float>();
        transform.Rotate(0,0,rotationInput);

        if(rotationInput < 0)
        {
            rightThrustParticles.Play();
        }
        else if(rotationInput > 0)
        {
            leftThrustParticles.Play();
            
        }
        else
        {
            leftThrustParticles.Stop();
            rightThrustParticles.Stop();
        }


        rb.freezeRotation = false;
    }
}
