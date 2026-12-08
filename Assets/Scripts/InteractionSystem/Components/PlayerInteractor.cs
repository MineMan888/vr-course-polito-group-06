using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float radius = 2.0f;
    [SerializeField] private LayerMask interactableLayers;
    [SerializeField] Collider[] buffer = new Collider[32];
    [SerializeField] private InputActionReference interactAction;
    private IInteractable focused;
    public event Action<IInteractable> FocusChanged;

    private void OnEnable()
    {
        if (interactAction != null)
        {
            interactAction.action.Enable();
            interactAction.action.performed += OnInteract;
        }
    }
    private void OnDisable()
    {
        if(interactAction != null)
        {
            interactAction.action.Disable();
            interactAction.action.performed -= OnInteract;
        }
        if(focused as UnityEngine.Object != null) focused.OnFocusLost();
        focused = null;
        FocusChanged?.Invoke(null);
    }
    private void OnInteract(InputAction.CallbackContext context)
    {
        if((focused as UnityEngine.Object)!=null && focused.CanInteract())
        {
            focused.Interact(gameObject);
        }
    } 
    private void Update()
    {
        IInteractable nearest = FindNearestInteractable();
        UpdateFocus(nearest);
    }

    private IInteractable FindNearestInteractable()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, buffer, interactableLayers, QueryTriggerInteraction.Collide);
        IInteractable nearest = null;
        float bestDistSq = float.MaxValue;

        for(int i = 0; i<count; i++)
        {
            Collider col = buffer[i];
            if (col == null) continue;
            IInteractable interactable = col.GetComponentInParent<IInteractable>();
            if(interactable == null) continue;
            if(!interactable.CanInteract()) continue;
            float distSq = (col.transform.position - transform.position).sqrMagnitude;
            if (distSq < bestDistSq) {
                bestDistSq = distSq;
                nearest = interactable;
            }
        }
        return nearest;
    }

    private void UpdateFocus(IInteractable nearest)
    {
        if(ReferenceEquals(focused, nearest)) return;
        if ((focused as UnityEngine.Object) != null)
            focused.OnFocusLost();
        focused = nearest;
        focused?.OnFocusGained();
        FocusChanged?.Invoke(focused);
    }
    
}
