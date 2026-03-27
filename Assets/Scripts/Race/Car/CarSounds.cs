using UnityEngine;
using Unity.Netcode;

public class CarAudioController : NetworkBehaviour
{
    [Header("Audio Sources")]
    public AudioSource engineAudioSource;
    public AudioSource collisionAudioSource;

    [Header("Audio Clips")]
    public AudioClip idleClip;
    public AudioClip accelerateClip;
    public AudioClip collisionClip;

    [Header("Engine Settings")]
    public float minPitch = 0.8f;
    public float maxPitch = 2.5f;
    public float minVolume = 0.3f;
    public float maxVolume = 1f;

    private Rigidbody rb;
    private bool isAccelerating;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            if (engineAudioSource != null) engineAudioSource.enabled = false;
            if (collisionAudioSource != null) collisionAudioSource.enabled = false;
            return;
        }

        // In Parent suchen
        rb = GetComponentInParent<Rigidbody>();

        if (engineAudioSource != null && idleClip != null)
        {
            engineAudioSource.clip = idleClip;
            engineAudioSource.loop = true;
            engineAudioSource.Play();
        }

        // Collision Listener auf Root registrieren
        CollisionReporter reporter = GetComponentInParent<CollisionReporter>();
        if (reporter == null)
            reporter = transform.root.gameObject.AddComponent<CollisionReporter>();
        reporter.OnCollisionEnterEvent += HandleCollision;
    }

    void Update()
    {
        if (!IsOwner) return;
        if (rb == null) return;

        float currentSpeed = rb.linearVelocity.magnitude;
        float speedRatio = Mathf.Clamp01(currentSpeed / 44f);

        float verticalInput = Input.GetAxis("Vertical");
        isAccelerating = Mathf.Abs(verticalInput) > 0.1f;

        UpdateEngineSound(speedRatio);
    }

    void UpdateEngineSound(float speedRatio)
    {
        if (engineAudioSource == null) return;

        engineAudioSource.pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
        engineAudioSource.volume = Mathf.Lerp(minVolume, maxVolume, speedRatio);

        if (isAccelerating && accelerateClip != null)
        {
            if (engineAudioSource.clip != accelerateClip)
            {
                engineAudioSource.clip = accelerateClip;
                engineAudioSource.loop = true;
                engineAudioSource.Play();
            }
        }
        else if (!isAccelerating && idleClip != null)
        {
            if (engineAudioSource.clip != idleClip)
            {
                engineAudioSource.clip = idleClip;
                engineAudioSource.loop = true;
                engineAudioSource.Play();
            }
        }
    }

    void HandleCollision(Collision collision)
    {
        if (!IsOwner) return;

        float impactForce = collision.relativeVelocity.magnitude;
        if (impactForce < 3f) return;

        if (collisionAudioSource != null && collisionClip != null)
        {
            float volume = Mathf.Clamp01(impactForce / 20f);
            collisionAudioSource.PlayOneShot(collisionClip, volume);
        }
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        CollisionReporter reporter = GetComponentInParent<CollisionReporter>();
        if (reporter != null)
            reporter.OnCollisionEnterEvent -= HandleCollision;
    }
}