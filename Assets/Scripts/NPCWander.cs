using System.Collections;
using UnityEngine;

public class NPCWanderer : MonoBehaviour
{
    [Header("Wander Area")]
    public float WanderWidth = 5;
    public float wanderHeight = 5;
    public Vector2 startingPosition;

    public float pauseDuration = 1;
    public float speed = 2;
    public Vector2 target;

    private Rigidbody2D rb;
    private bool isPaused;

    private void Awake(){
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable(){
        target = GetRandomTarget();
    }

    private void Update(){
        if(isPaused){
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if(Vector2.Distance(transform.position, target) < .1f){
            StartCoroutine(PausePickNewDestination());
        }

        Vector2 direction = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }

    IEnumerator PausePickNewDestination(){
        isPaused = true;
        yield return new WaitForSeconds(pauseDuration);

        target = GetRandomTarget();
        isPaused = false;
    }

    public void OnCollisionEnter2D(Collision2D collision){
        StartCoroutine(PausePickNewDestination());
    }

    private Vector2 GetRandomTarget(){
        float halfWidth = WanderWidth / 2;
        float halfHeight = wanderHeight / 2;
        int edge = Random.Range(0, 4); //doesn't include 4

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

    private void OnDrawGismosSelected(){
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(startingPosition, new Vector3(WanderWidth, wanderHeight, 0));
    }
}
