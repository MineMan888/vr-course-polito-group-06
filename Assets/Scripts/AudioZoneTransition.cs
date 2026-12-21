using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Put this on a GameObject with a BoxCollider (Is Trigger = true) placed right past the first door.
///
/// - On Play: plays the initial audio and transitions immediately to the "before door" AudioMixer snapshot.
/// - When the Player crosses the trigger: transitions to the "after door" AudioMixer snapshot
///   and starts the second audio source.
///
/// Note: works even if the Player GameObject is Untagged because it also checks for PlayerController.
/// </summary>
[RequireComponent(typeof(Collider))]
public class AudioZoneTransition : MonoBehaviour
{
    [Header("Audio Sources")]
    [Tooltip("Audio played until the player crosses the door (e.g. BackgroundAudio).")]
    [SerializeField] private AudioSource beforeDoorSource;

    [Tooltip("Audio started after the player crosses the door.")]
    [SerializeField] private AudioSource afterDoorSource;

    [Header("Audio Mixer Snapshots")]
    [Tooltip("Snapshot active before crossing the door (Before group = 0 dB, After group = -80 dB).")]
    [SerializeField] private AudioMixerSnapshot beforeDoorSnapshot;

    [Tooltip("Snapshot active after crossing the door (Before group = -80 dB, After group = 0 dB).")]
    [SerializeField] private AudioMixerSnapshot afterDoorSnapshot;

    [Header("Transition Settings")]
    [Tooltip("Crossfade duration in seconds.")]
    [SerializeField] [Min(0f)] private float transitionDuration = 1.5f;

    [Tooltip("Trigger only the first time the player crosses the door.")]
    [SerializeField] private bool onlyOnce = true;

    [Tooltip("Stop the initial AudioSource once the fade-out finishes.")]
    [SerializeField] private bool stopBeforeSourceAfterTransition = true;

    [Tooltip("Optional fallback tag to identify the player.")]
    [SerializeField] private string playerTag = "Player";

    private bool hasTriggered;
    private Coroutine stopCoroutine;

    private void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col != null && !col.isTrigger)
            Debug.LogWarning($"[AudioZoneTransition] The Collider on '{name}' should have 'Is Trigger' enabled.");

        if (beforeDoorSnapshot != null)
            beforeDoorSnapshot.TransitionTo(0f);

        if (beforeDoorSource != null && !beforeDoorSource.isPlaying)
            beforeDoorSource.Play();

        if (afterDoorSource != null && afterDoorSource.playOnAwake)
            afterDoorSource.Stop();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered && onlyOnce)
            return;

        if (!IsPlayer(other))
            return;

        TriggerAfterDoorAudio();
    }

    public void TriggerAfterDoorAudio()
    {
        hasTriggered = true;

        if (afterDoorSnapshot != null)
            afterDoorSnapshot.TransitionTo(transitionDuration);

        if (afterDoorSource != null && !afterDoorSource.isPlaying)
            afterDoorSource.Play();

        if (stopBeforeSourceAfterTransition && beforeDoorSource != null)
        {
            if (stopCoroutine != null)
                StopCoroutine(stopCoroutine);
            stopCoroutine = StartCoroutine(StopSourceAfterDelay(beforeDoorSource, transitionDuration));
        }
    }

    private bool IsPlayer(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
            return true;

        return !string.IsNullOrEmpty(playerTag) && other.CompareTag(playerTag);
    }

    private IEnumerator StopSourceAfterDelay(AudioSource source, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        if (source != null)
            source.Stop();

        stopCoroutine = null;
    }

    private void OnDrawGizmos()
    {
        if (GetComponent<Collider>() is BoxCollider box)
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.25f);
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.85f);
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
