using UnityEngine;
using UnityEngine.Serialization;

public class HazardBehavior : MonoBehaviour
{
    //public GameObject basicmin;
    //public GameObject stubbornmin;
    //public GameObject evilmin;
    
    // FOR BASIC
    public Transform basicTarget;
    private Vector3 basicStart; // setting my start position

    // FOR STUBBORN
    [SerializeField] private float distanceToCover;
    [SerializeField] private float speed;
    
    public Vector3 startingPosition;
    private Rigidbody myBody;

    [FormerlySerializedAs("bounce")] public bool stubborn;

    public Transform moveToObj;
    private Vector3 targetPosition; // unclear variable name
    

    
    void Start()
    {
        basicStart = transform.position; // for basic hazard ? girl i am losing my mind nothing is working
        myBody = GetComponent<Rigidbody>();
        targetPosition = moveToObj.position;
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, targetPosition) < 0.2f)
        {
            if (stubborn) // side to side guys
            {
                Stubborn();
            }
            else
            {
                Basic();
            }
        }
    }
    

    public void Basic() // respawning guys
    {
        transform.position = basicStart;
        
        /*transform.position = Vector3.MoveTowards(transform.position, basicTarget.position, 2 * Time.deltaTime);
        if (Vector3.Distance(transform.position, basicTarget.position) < 0.5f) // holy trial and error batman
        {
            transform.position = basicStart;
        }*/
    }
    
    public void Stubborn() // back and forth guys
    {
        if (targetPosition == moveToObj.position)
        {
            targetPosition = startingPosition;
        }
        else
        {
            targetPosition = moveToObj.position;
        }
        
        // old code that i was using to move these things around
        /*Vector3 v = startingPosition;
        v.y += distanceToCover * Mathf.Sin(Time.time * speed);
        transform.position = v;*/
    }
}
