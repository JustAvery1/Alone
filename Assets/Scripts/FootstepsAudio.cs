using UnityEngine;

public class FootstepAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private FirstPersonController controller;
    [SerializeField] private AudioSource audioSource;

    [Header("Settings")]
    [SerializeField] private float stepDistance = 1.8f;
    [SerializeField] private float minimumSpeed = 0.5f;

    private float distanceTravelled = 0f;

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;

        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;

        if (!controller.IsGrounded || speed < minimumSpeed)
        {
            distanceTravelled = 0f;
            return;
        }

        distanceTravelled += speed * Time.deltaTime;

        if (distanceTravelled >= stepDistance)
        {
            PlayFootstep();
            distanceTravelled -= stepDistance;
        }
    }

    private void PlayFootstep()
    {
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(audioSource.clip);
    }
}