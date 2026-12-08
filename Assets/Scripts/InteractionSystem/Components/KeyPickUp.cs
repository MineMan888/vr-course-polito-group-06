using UnityEngine;
using UnityEngine.Events;

public class KeyPickup : CarryableItem
{
    [SerializeField] private UnityEvent onUsed;

    public void Consume()
    {
        onUsed?.Invoke();
        Destroy(gameObject);
    }
}