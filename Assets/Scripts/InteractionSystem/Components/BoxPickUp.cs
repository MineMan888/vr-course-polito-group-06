using UnityEngine;
using UnityEngine.Events;

public class BoxPickUp : CarryableItem
{
    [SerializeField] private UnityEvent onPlaced;

    public void PlaceAt(Transform targetPoint, bool canPickUpAgain = false)
    {
        transform.SetParent(null, true);
        transform.SetPositionAndRotation(targetPoint.position, targetPoint.rotation);

        SetPhysics(true);
        if (interactable != null) interactable.SetEnabled(canPickUpAgain);

        onPlaced?.Invoke();
    }
}