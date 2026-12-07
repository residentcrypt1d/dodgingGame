using System;
using System.Numerics;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Vector3 = UnityEngine.Vector3; //if we wanted to edit UI or change scenes, these things wouldn't be accessible through an MB script


public class PlayerBehavior : MonoBehaviour
{
    public GameObject startScreen;
    public GameObject playerSphere;
    public GameObject powerup;
    
    private InputAction upButton;
    private InputAction downButton;
    private InputAction leftButton;
    private InputAction rightButton;

    private AudioSource ohGodOhNo;
    public Vector3 startPosition;

    public int playerSpeed = 2;
    public GameObject powerUpRef;
    
    
    void Awake()
    {
        startPosition = transform.position;
        playerSpeed = 2;
    }

    void Start() // setting up our input system yay
    {
        upButton = InputSystem.actions.FindAction("Up");
        downButton = InputSystem.actions.FindAction("Down");
        leftButton = InputSystem.actions.FindAction("Left");
        rightButton = InputSystem.actions.FindAction("Right");

        ohGodOhNo = GetComponent<AudioSource>();
    }
    
    void Update()
    {
        PlayerMovement();
    }
    
    
    void OnTriggerEnter(Collider other) // this gives us information on the thing we collided with !!
    {
        Debug.Log("ew ew ew gross it's an [OBJECT]");
        if (other.gameObject.CompareTag("Enemy"))
        {
            ohGodOhNo.Play();
            transform.position = startPosition;
            playerSpeed -= 2;
            powerUpRef.SetActive(true);
        }

        if (other.gameObject.CompareTag("PowerUp"))
        {
            Debug.Log("zoom");
            playerSpeed += 2;
            powerUpRef.SetActive(false);
        }
        if (other.gameObject.CompareTag("EndGame"))
        {
            EndGame();
        }
    }

    void PlayerMovement()
    {
        Vector3 playerPosition = transform.position; 
        
        // resetting position when they move out of bounds
        if (playerPosition.y>= 6f || playerPosition.y<= -6f)
        {
            playerPosition.y = 0f;
        }
        if (playerPosition.x<= -11f || playerPosition.x>= 11f)
        {
            playerPosition.x = 0f;
        }
        
        // moving our sphere aw yeah
        if(upButton.IsPressed())
        {
            playerPosition.y += playerSpeed * Time.deltaTime;
        }
        if(downButton.IsPressed())
        {
            playerPosition.y -= playerSpeed * Time.deltaTime;
        }
        if (leftButton.IsPressed())
        {
            playerPosition.x -= playerSpeed * Time.deltaTime;
        }
        if (rightButton.IsPressed())
        {
            playerPosition.x += playerSpeed * Time.deltaTime;
        }
        transform.position = playerPosition;
    }
    
    public void EndGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
