using UnityEngine;

public class PlayerCarry : MonoBehaviour
{
    [SerializeField] private Transform holdPoint;

    public CarryableItem CurrentItem {get; private set;}
    public bool IsHoldingItem => CurrentItem != null;

    public bool TryPickUp(CarryableItem item)
    {
        if (IsHoldingItem || holdPoint == null) return false;

        CurrentItem = item;
        item.AttachTo(holdPoint);
        return true;
    }

    public CarryableItem ReleaseItem()
    {
        CarryableItem item = CurrentItem;
        CurrentItem = null;
        return item;
    }
}