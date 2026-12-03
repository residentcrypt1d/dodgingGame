using UnityEngine;

public class GameManager : MonoBehaviour
{
    // TO SPAWN STUFF
    public GameObject hazardScript;
    
    
    public GameObject basicObj;

    public Transform[] basicTargets;
    
    //public GameObject[] basicObj;
    //public GameObject[] stubbornObj;
    //public GameObject[] evilObj;
    
    public int[] spawns;
    
    // GAME SCREENS

    void Start()
    {
        //hazardScript = GetComponent<GameObject>();

        for (int i = 0; i < 5; i++)
        {
            Vector3 newPos = Vector3.zero;
            newPos.x = Random.Range(-9, 9);
            newPos.y = Random.Range(-5, 5);
            GameObject newObj = Instantiate (basicObj, newPos, Quaternion.identity);
            int randomNum = Random.Range(0, 2);
            
            // newObj.GetComponent<HazardBehavior>().basicTarget[randomNum]; // i totally goofed this but idk how to fix it :-(
        }
    }
}
