using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Events;

public class BoxPickUp : MonoBehaviour
{
    [SerializeField] private string keyId = "WoodenBox";
    [SerializeField] private UnityEvent onPickedUp;
    [SerializeField] private UnityEvent onPlaced;

    private Interactable interactable;
    private Collider[] colliders;
    private Rigidbody rb;

    public void Awake()
    {
        interactable = GetComponent<Interactable>();
        colliders = GetComponentsInChildren<Collider>();
        rb = GetComponent<Rigidbody>();
    }

    public void PickUp(GameObject interactor)
    {
        if (interactor.TryGetComponent(out PlayerCarry carry))
        {
            if (carry.TryPickUp(this))
            {
                onPickedUp?.Invoke();
            }
            else
            {
                Debug.Log("Hai già una cassa in mano!");
            }
        }
    }
    public void AttachTo(Transform holdPoint)
    {
        if(interactable != null) interactable.SetEnabled(false);
        SetPhysics(false);

        transform.SetParent(holdPoint, true);
        transform.SetPositionAndRotation(holdPoint.position, holdPoint.rotation);
    }

    public void PlaceAt(Transform targetPoint, bool canPickUpAgain = false)
    {
        transform.SetParent(null, true);
        transform.SetPositionAndRotation(targetPoint.position, targetPoint.rotation);

        SetPhysics(true);
        if (interactable != null) interactable.SetEnabled(canPickUpAgain);

        onPlaced?.Invoke();
    }

    public void SetPhysics(bool active)
    {
        foreach (Collider col in colliders)
        {
            col.enabled = active;
        }
        if (rb != null) rb.isKinematic = active;
    }
}