using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] private AudioSource footstepAudio;
    [SerializeField] private float walkInterval = 0.45f;
    [SerializeField] private float runInterval = 0.28f;

    private CharacterController controller;
    private float stepTimer;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void LateUpdate()
    {
        Vector3 velocity = controller.velocity;
        velocity.y = 0;

        float speed = velocity.magnitude;

        if (!controller.isGrounded || speed < 0.1f)
        {
            stepTimer = 0f;
            return;
        }

        if (footstepAudio == null)
            return;

        float interval = speed > 7f
            ? runInterval
            : walkInterval;

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            footstepAudio.Play();
            stepTimer = interval;
        }
    }
}