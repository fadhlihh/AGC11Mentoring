using UnityEngine;

public class InteractDetector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable != null)
        {
            interactable.Interact();
        }
    }
}
