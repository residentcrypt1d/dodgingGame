using UnityEngine;

public class GameManager : MonoBehaviour
{
    // TO SPAWN STUFF
    public GameObject hazardScript;
    
    public GameObject[] basicObj;
    public GameObject[] stubbornObj;
    public GameObject[] evilObj;
    
    public int[] spawns;
    
    // GAME SCREENS

    void Start()
    {
        //hazardScript = GetComponent<GameObject>();

        for (int i = 0; i < basicObj.Length; i++)
        {
            GameObject newObj = Instantiate (basicObj[i], transform.position, Quaternion.identity);
        }
    }

    void Update()
    {
        // for loop for basic
        // for loop for stubborn
        // for loop for evil
    }
}
