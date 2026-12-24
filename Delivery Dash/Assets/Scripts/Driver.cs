using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Driver : MonoBehaviour
{
    [SerializeField] float currentSpeed = .05f;
    [SerializeField] float steerSpeed = 0.9f;
    [SerializeField] float boostSpeed = 0.1f;
    [SerializeField] float regularSpeed = .05f;

    [SerializeField] TMP_Text boostText;


    void Start()
    {
        boostText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Boost"))
        {
            currentSpeed = boostSpeed;
            boostText.gameObject.SetActive(true);
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        boostText.gameObject.SetActive(false);
        currentSpeed = regularSpeed;
    }


    void Update()
    {

        float move = 0f;
        float steer = 0f;
        
        if(Keyboard.current.upArrowKey.isPressed)
        {
            move = 100f;
        }
        
        if(Keyboard.current.downArrowKey.isPressed)
        {
            move = -100f;
        }
        
        if(Keyboard.current.leftArrowKey.isPressed)
        {
            steer = 100f;   
        }
        
        if(Keyboard.current.rightArrowKey.isPressed)
        {
            steer = -100f;
        }
        
        float moveAmount = move * currentSpeed * Time.deltaTime;
        float steerAmount = steer * steerSpeed * Time.deltaTime;

        transform.Translate(0,moveAmount, 0);
        transform.Rotate(0,0,steerAmount);
        
        
    }
}
