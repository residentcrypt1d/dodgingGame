using UnityEngine;

public class HazardBehavior : MonoBehaviour
{
    public GameObject basicmin;
    public GameObject stubbornmin;
    public GameObject evilmin;
    
    // FOR BASIC
    public Transform basicTarget;
    private Vector3 basicStart; // setting my start position

    // FOR STUBBORN
    [SerializeField] private float distanceToCover;
    [SerializeField] private float speed;
    public Vector3 startingPosition;
    
    // FOR EVIL
    /*Rigidbody rb;
    public Transform playerCharacter;
    public Transform evilTarget;*/

    
    void Start()
    {
        basicStart = transform.position; // for basic hazard
    }

    public void Basic()
    {
        transform.position = Vector3.MoveTowards(transform.position, basicTarget.position, 2 * Time.deltaTime);
        if (Vector3.Distance(transform.position, basicTarget.position) < 0.5f) // holy trial and error batman
        {
            transform.position = basicStart;
        }
    }
    
    public void Stubborn()
    {
        Vector3 v = startingPosition;
        v.y += distanceToCover * Mathf.Sin(Time.time * speed);
        transform.position = v;
    }

    /*public void Evil() // this would only work under fixed update #physics
    {
        Vector3 target = transform.position + transform.forward + transform.right * Time.deltaTime; // pikmin looks around for the player
        Vector3 playerDirection = playerCharacter.position - transform.position;
        
        if (Vector3.Dot(playerDirection.normalized,transform.forward) > 0.5f 
            && playerDirection.magnitude<50) // is the player within the pikmin's sight?
            
            if (Physics.Raycast(transform.position,playerDirection,out RaycastHit hit,50)) 
                // what's btwn pikmin and the player?

                if (hit.transform.CompareTag("Player")) // forcing myself to learn tags i die i die i die
                    target = playerCharacter.position; // make the player pikmin target
        transform.position = Vector3.MoveTowards(transform.position, evilTarget.position, 2 * Time.deltaTime);
        
        Vector3 targetDirection=(target - transform.position).normalized;
        rb.AddForce(targetDirection * 10); // head towards the target position (10 is its speed)
        rb.MoveRotation(Quaternion.LookRotation(targetDirection)); // look @ the player
    }*/

   // commented that one out because my brain is too cooked to figure out how to get the rigidbody of an instantiated object shoutout benadryl
}
