//script for map transitions
using Unity.Cinemachine;
using UnityEngine;

public class mapTransition : MonoBehaviour
{
    //boundary for map
    [SerializeField] PolygonCollider2D mapBoundary;
    //confining boundaries
    CinemachineConfiner2D confiner;
    //direction
    [SerializeField] Direction direction;
    //pushing character a bit further so it doesn't constantly trigger transitions
    [SerializeField] float additivePos = 2;

    //direction of possible movements
    enum Direction {Up, Down, Left, Right}

    private void Awake(){
        confiner = FindFirstObjectByType<CinemachineConfiner2D>(); 
    }

    private void OnTriggerEnter2D(Collider2D collision){
        //making sure its player
        if(collision.gameObject.CompareTag("Player")){
            //lets camera follow
            confiner.BoundingShape2D = mapBoundary;
            //calls updating player pos
            UpdatePlayerPosition(collision.gameObject);

            //update ui
            MapController_Manual.Instance?.HighlightArea(mapBoundary.name);
        }
    }

    //updating player position when entering new map
    private void UpdatePlayerPosition(GameObject player){
        Vector3 newPos = player.transform.position;

        //additive positioning logic for all directions
        switch (direction){
            case Direction.Up:
            newPos.y += additivePos;
            break;
            case Direction.Down:
            newPos.y -= additivePos;
            break;
            case Direction.Left:
            newPos.x += additivePos;
            break;
            case Direction.Right:
            newPos.x -= additivePos;
            break;
        }

        //updating player positioning with new position
        player.transform.position = newPos;
    }
}
