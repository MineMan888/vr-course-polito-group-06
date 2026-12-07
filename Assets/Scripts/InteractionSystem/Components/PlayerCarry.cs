using UnityEngine;

public class PlayerCarry : MonoBehaviour
{
    [SerializeField] private Transform holdPoint;

    public BoxPickUp CurrentBox {get; private set;}
    public bool IsHoldingBox => CurrentBox != null;

    public bool TryPickUp(BoxPickUp box)
    {
        if (IsHoldingBox || holdPoint == null) return false;

        CurrentBox = box;
        box.AttachTo(holdPoint);
        return true;
    }

    public BoxPickUp ReleaseBox()
    {
        BoxPickUp box = CurrentBox;
        CurrentBox = null;
        return box;
    }
}