using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioSource footstepAudio;
    [SerializeField] private float walkInterval = 0.45f;
    [SerializeField] private float runInterval = 0.28f;
    [SerializeField] private float runThreshold = 8.5f;

    private CharacterController controller;
    private float stepTimer;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector3 velocity = controller.velocity;
        velocity.y = 0;

        float speed = velocity.magnitude;

        if (!controller.isGrounded || speed < 0.1f)
        {
            stepTimer = 0f;
            return;
        }

        if (footstepAudio == null || footstepAudio.clip == null)
            return;

        float interval = speed > runThreshold
            ? runInterval
            : walkInterval;

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            footstepAudio.PlayOneShot(footstepAudio.clip);
            stepTimer = interval;
        }
    }
}