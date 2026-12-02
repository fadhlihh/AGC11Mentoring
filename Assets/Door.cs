using UnityEngine;

public class Door : Interactable
{
    public override void Interact()
    {
        transform.rotation = Quaternion.Euler(0, 90, 0);
    }
}
