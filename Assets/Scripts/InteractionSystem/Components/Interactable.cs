using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField] private string displayName = "Press E";
    [SerializeField] private bool isEnabled = true;
    [SerializeField] private UnityEvent<GameObject> onInteract;
    [SerializeField] private float outlineWidth = 5f;
    private Outline outline;
    private void Awake()
    {
        outline = gameObject.AddComponent<Outline>();
        outline.OutlineMode = Outline.Mode.OutlineVisible;
        outline.OutlineColor = Color.yellow;
        outline.OutlineWidth = outlineWidth;
        outline.enabled = false;
    }
    public string DisplayName => displayName;

    public bool CanInteract() => isEnabled;

    public void Interact()
    {
        onInteract?.Invoke(gameObject);
    }

    public void OnFocusGained()
    {
        outline.enabled = true;
    }

    public void OnFocusLost()
    {
        outline.enabled = false;
    }

    public void Interact(GameObject interactor)
    {
        onInteract?.Invoke(interactor);
    }
    public void SetEnabled(bool value)
    {
        isEnabled = value;
        if (!isEnabled)
        {
            OnFocusLost();
        }
    }
}
