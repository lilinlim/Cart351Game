using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableInRange = null; //closest interactable
    public GameObject interactionIcon;

    void Start()
    {
        interactionIcon.SetActive(false); //making sure it doesn't show in the beginning
    }

    public void OnInteract(InputAction.CallbackContext context){
        if(context.performed){
            interactableInRange?.Interact(); 
        }
    }

    //make sure that the trigger is checked
    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.TryGetComponent(out IInteractable interactable) //checking if interactable script on object
        && interactable.CanInteract()){ //making sure it can interact
            interactableInRange = interactable;
            interactionIcon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision){
        if(collision.TryGetComponent(out IInteractable interactable) //checking if interactable script on object
        && interactable == interactableInRange){ //making sure its the same interactable as the one selected
            interactableInRange = null; //moved away
            interactionIcon.SetActive(false);
        }
    }
}
