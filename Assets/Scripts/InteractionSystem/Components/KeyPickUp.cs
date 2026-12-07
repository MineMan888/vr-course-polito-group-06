using UnityEngine;
using UnityEngine.Events;

public class KeyPickup : MonoBehaviour
{
    [SerializeField] private string keyId = "MainDoorKey";
    [SerializeField] private UnityEvent onPickedUp;

    public void PickUp(GameObject interactor)
    {
        if (interactor.TryGetComponent(out PlayerInventory inventory))
        {
            inventory.AddKey(keyId);
            onPickedUp?.Invoke();
            Destroy(gameObject);
        }
    }
}