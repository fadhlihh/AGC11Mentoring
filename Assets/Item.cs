using UnityEngine;

public class Item : Interactable
{
    public override void Interact()
    {
        Destroy(gameObject);
    }
}
