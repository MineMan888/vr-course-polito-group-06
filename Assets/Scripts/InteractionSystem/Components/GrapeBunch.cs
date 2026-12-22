using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class GrapeBunch : CarryableItem
{
     [SerializeField] public UnityEvent onThrown;
     [SerializeField] public UnityEvent onDestroy;
     [SerializeField] private float throwOffset = 0.5f;
     [SerializeField] private bool isThrown = false;

    private AudioSource audioSource;

    public bool GetThrown => isThrown;

    protected override void Awake()
    {
        base.Awake();
        audioSource = GetComponent<AudioSource>();
    }

    public void Throw(Vector3 direction, float force)
    {
        transform.SetParent(null, true);
        transform.SetPositionAndRotation(transform.position + direction.normalized * throwOffset, transform.rotation);
        SetPhysics(true);
        rb.AddForce(direction * force, ForceMode.Impulse);
        interactable.SetEnabled(true);
        isThrown = true;
        PlayInteractionSound();
        onThrown?.Invoke();
    }
    public void Consume()
    {
        onDestroy?.Invoke();
        Destroy(gameObject);
    }
    public override void AttachTo(Transform HoldPoint)
    {
        base.AttachTo(HoldPoint);
        isThrown = false;
        PlayInteractionSound();
    }

    private void PlayInteractionSound()
    {
        if (audioSource != null && audioSource.enabled)
            audioSource.Play();
    }
}
