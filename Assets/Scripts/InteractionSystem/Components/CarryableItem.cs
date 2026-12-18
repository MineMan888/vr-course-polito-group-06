using UnityEngine;
using UnityEngine.Events;

public abstract class CarryableItem : MonoBehaviour
{
    [SerializeField] protected string itemId;
    [SerializeField] private Vector3 holdPositionOffset;
    [SerializeField] private Vector3 holdRotationOffset;
    [SerializeField] private UnityEvent onPickedUp;

    protected Interactable interactable;
    private Collider[] colliders;
    protected Rigidbody rb;

    public string ItemId => itemId;

    protected virtual void Awake()
    {
        interactable = GetComponentInChildren<Interactable>();
        colliders = GetComponentsInChildren<Collider>();
        rb = GetComponent<Rigidbody>();
    }

    public void PickUp(GameObject interactor)
    {
        if (interactor.TryGetComponent(out PlayerCarry carry))
        {
            if (carry.TryPickUp(this))
                onPickedUp?.Invoke();
            else
                Debug.Log("Hai già qualcosa in mano!");
        }
    }

    public virtual void AttachTo(Transform holdPoint)
    {
        if (interactable != null) interactable.SetEnabled(false);
        SetPhysics(false);

        transform.SetParent(holdPoint, true);
        transform.localPosition = holdPositionOffset;
        transform.localRotation = Quaternion.Euler(holdRotationOffset);
    }

    protected void SetPhysics(bool active)
    {
        foreach (Collider col in colliders)
            col.enabled = active;

        if (rb != null)
            rb.isKinematic = !active;
    }
}