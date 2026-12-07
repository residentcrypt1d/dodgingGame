using System.Numerics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

public class GameManager : MonoBehaviour
{
    // SPAWNING OUR GUYS
    
    public Transform[] basicTargets;
    public Transform[] stubbornTargets;
    
    public GameObject[] newObj;
    
    public int[] spawns;
    
    // GAME SCREENS
    private bool gameStarted = false;
    private InputAction spaceButton;

    void Start()
    {
        spaceButton =  InputSystem.actions.FindAction("Space");
        
        for (int i = 0; i < 5; i++) // for loop for back n forth guys. in THEORY. sobbing
        {
            Vector3 newPos = Vector3.zero;
            newPos.x = Random.Range(-9, 9);
            newPos.y = Random.Range(-5, 5);
            GameObject newBasic = Instantiate (newObj[0], newPos, Quaternion.identity);
            
            int randomNum = Random.Range(0, 1);
            
            //newBasic.GetComponent<HazardBehavior>().moveToObj = basicTargets[randomNum];
        }
        
        for (int i = 0; i < 5; i++) // for loop for the other guys
        {
            Vector3 newPosition = Vector3.zero;
            newPosition.x = Random.Range(-8, 8);
            newPosition.y = Random.Range(-5, 5);
            GameObject newStubborn = Instantiate(newObj[1], newPosition, Quaternion.identity);

            int randomNum = Random.Range(0, 1);
            
            //newStubborn.GetComponent<HazardBehavior>().moveToObj = stubbornTargets[randomNum];
        }
    }

    void Update()
    {
        StartGame();
    }

    void StartGame()
    {
        if (spaceButton.WasPressedThisFrame() && gameStarted == false)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            gameStarted = true;
        }
        
        if (gameStarted)
        {
            spaceButton.Disable();
        }
    }
}
