using System.Collections;
using UnityEngine;

public class NPCWanderer : MonoBehaviour
{
    //wander zone limits
    [Header("Wander Area")]
    public float WanderWidth = 5;
    public float wanderHeight = 5;
    public Vector2 startingPosition; //where NPC begins

    [Header("Movement")]
    public float pauseDuration = 1; //pause length
    public float speed = 2; //speed of movement
    public Vector2 target;

    private Rigidbody2D rb;
    private bool isPaused;

    //new values for destination picking
    private bool goingDestination; //makes sure its actually going to the destination
    private bool hasDestination; //makes sure it has somewhere to go
    public bool atDestination { get; private set; } //reached destination

    private void Awake(){
        rb = GetComponent<Rigidbody2D>();
    }

    //setting values
    private void OnEnable(){
        isPaused = false;
        goingDestination = false;
        hasDestination = false;
        atDestination = false;

        //picks random destination right from the start
        target = GetRandomTarget();
    }

    private void Update(){
        if(goingDestination){
            if(!hasDestination){
                rb.linearVelocity = Vector2.zero; //pauses movement
                return;
            } if(Vector2.Distance(transform.position, target) < 0.1f){
                rb.linearVelocity = Vector2.zero;
                hasDestination = false;
                atDestination = true;
                return;
            }

            Vector2 direction = (target - (Vector2)transform.position).normalized;

            rb.linearVelocity = direction * speed;
            return;
        }

        //wandering
        if(isPaused){
            rb.linearVelocity = Vector2.zero; //pauses movement
            return;
        }

        //makes sure the npc is close to target destination
        if(Vector2.Distance(transform.position, target) < .1f){
            //starts the timer to pause and pick new destination
            StartCoroutine(PausePickNewDestination());
            return;
        }

        //calculates the straight line to target
        Vector2 wanderDirection = (target - (Vector2)transform.position).normalized;
        //moves toward target
        rb.linearVelocity = wanderDirection * speed;
    }

    //sends NPC to a location
    public void MoveTo(Vector2 destination){
        StopAllCoroutines();

        goingDestination = true; //going somewhere
        hasDestination = true; //has somewhere to go
        atDestination = false; //not there yet
        isPaused = false; //in movement

        target = destination;
    }

    //pauses npc at its destination
    public void StopAtDestination(){
        goingDestination = false; //not moving
        atDestination = true; //reached destination
        rb.linearVelocity = Vector2.zero;
    }

    public void ResumeWandering(){
        StopAllCoroutines();
        
        goingDestination = false;
        hasDestination = false;
        atDestination = false;
        isPaused = false;

        target = GetRandomTarget();
    }

    //if paused, lets it move in another direction
    private IEnumerator PausePickNewDestination(){
        if(isPaused)
            yield break;

        isPaused = true;
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(pauseDuration);

        target = GetRandomTarget();
        isPaused = false;
    }

    //when collides with something pauses and picks a new destination
    public void OnCollisionEnter2D(Collision2D collision){
        if(!goingDestination && !isPaused){
            StartCoroutine(PausePickNewDestination());
        }
    }

    //selects random target after pausing
    private Vector2 GetRandomTarget(){
        float halfWidth = WanderWidth / 2;
        float halfHeight = wanderHeight / 2;
        int edge = Random.Range(0, 4); //doesn't include last value, so 4 is excluded

        return edge switch{
            //left
            0 => new Vector2(startingPosition.x - halfWidth, 
                Random.Range(startingPosition.y - halfHeight, startingPosition.y + halfHeight)),
            //right
            1 => new Vector2(startingPosition.x + halfWidth, 
                Random.Range(startingPosition.y - halfHeight, startingPosition.y + halfHeight)),
            //bottom
            2 => new Vector2(Random.Range(startingPosition.x - halfWidth, startingPosition.x + halfWidth),
                startingPosition.y - halfHeight),
            //top
            _ => new Vector2(Random.Range(startingPosition.x - halfWidth, startingPosition.x + halfWidth),
                startingPosition.y + halfHeight),
        };
    }

    //test for visual guide
    private void OnDrawGizmosSelected(){ //check spelling giZmos not giSmos
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(startingPosition, new Vector3(WanderWidth, wanderHeight, 0));
    }
}
