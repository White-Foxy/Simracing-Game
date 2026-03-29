using UnityEngine;
using UnityEngine.InputSystem;

public class CarAudioController : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource engineAudioSource;
    public AudioSource collisionAudioSource;
    public AudioSource driftAudioSource;

    [Header("Audio Clips")]
    public AudioClip idleClip;
    public AudioClip accelerateClip;
    public AudioClip collisionClip;
    public AudioClip driftClip;

    [Header("Engine Settings")]
    public float minPitch = 0.8f;
    public float maxPitch = 2.5f;
    public float minVolume = 0.3f;
    public float maxVolume = 1f;

    [Header("Collision Settings")]
    public float minImpactForce = 3f;
    public float maxImpactForce = 20f;

    [Header("Drift Settings")]
    public float driftFadeSpeed = 3f;

    private Rigidbody rb;
    private bool isOwner = false;
    private bool usingAccelerateClip = false;
    private CollisionReporter reporter;
    private DriftTrails driftTrails;

    void Start()
    {
        StartCoroutine(InitWithDelay());
    }

    private System.Collections.IEnumerator InitWithDelay()
    {
        yield return new WaitForSeconds(0.3f);

        Unity.Netcode.NetworkObject netObj = GetComponentInParent<Unity.Netcode.NetworkObject>();
        if (netObj == null)
        {
            Debug.LogError("[Audio] NetworkObject nicht gefunden!");
            yield break;
        }

        isOwner = netObj.IsOwner;

        if (!isOwner)
        {
            if (engineAudioSource != null) engineAudioSource.enabled = false;
            if (collisionAudioSource != null) collisionAudioSource.enabled = false;
            if (driftAudioSource != null) driftAudioSource.enabled = false;
            yield break;
        }

        rb = transform.parent.GetComponentInChildren<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("[Audio] Rigidbody nicht gefunden!");
            yield break;
        }

        // Engine Sound starten
        if (engineAudioSource != null && idleClip != null)
        {
            engineAudioSource.clip = idleClip;
            engineAudioSource.loop = true;
            engineAudioSource.pitch = minPitch;
            engineAudioSource.volume = minVolume;
            engineAudioSource.Play();
        }

        // CollisionReporter auf Car-Objekt registrieren
        reporter = rb.gameObject.GetComponent<CollisionReporter>();
        if (reporter == null)
            reporter = rb.gameObject.AddComponent<CollisionReporter>();
        reporter.OnCollisionEnterEvent += HandleCollision;

        // DriftTrails Referenz holen
        driftTrails = transform.parent.GetComponentInChildren<DriftTrails>();

        // Drift Sound vorbereiten
        if (driftAudioSource != null && driftClip != null)
        {
            driftAudioSource.clip = driftClip;
            driftAudioSource.loop = true;
            driftAudioSource.volume = 0f;
            driftAudioSource.Play();
        }

        Debug.Log("[Audio] Erfolgreich initialisiert!");
    }

    void Update()
    {
        if (!isOwner || rb == null) return;
        if (!gameObject.activeInHierarchy) return;

        float currentSpeed = rb.linearVelocity.magnitude;
        float speedRatio = Mathf.Clamp01(currentSpeed / 44f);

        Keyboard keyboard = Keyboard.current;
        bool isAccelerating = keyboard != null &&
            (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ||
             keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed);

        UpdateEngineSound(speedRatio, isAccelerating);
        UpdateDriftSound();
    }

    void UpdateEngineSound(float speedRatio, bool isAccelerating)
    {
        if (engineAudioSource == null) return;

        if (isAccelerating && accelerateClip != null && !usingAccelerateClip)
        {
            engineAudioSource.clip = accelerateClip;
            engineAudioSource.loop = true;
            engineAudioSource.Play();
            usingAccelerateClip = true;
        }
        else if (!isAccelerating && idleClip != null && usingAccelerateClip)
        {
            engineAudioSource.clip = idleClip;
            engineAudioSource.loop = true;
            engineAudioSource.Play();
            usingAccelerateClip = false;
        }

        engineAudioSource.pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
        engineAudioSource.volume = Mathf.Lerp(minVolume, maxVolume, speedRatio);
    }

    void UpdateDriftSound()
    {
        if (driftAudioSource == null || driftTrails == null) return;

        float targetVolume = driftTrails.IsDrifting ? driftTrails.DriftIntensity : 0f;
        driftAudioSource.volume = Mathf.MoveTowards(
            driftAudioSource.volume, targetVolume, Time.deltaTime * driftFadeSpeed);
    }

    void HandleCollision(Collision collision)
    {
        if (!isOwner) return;

        float impactForce = collision.relativeVelocity.magnitude;
        if (impactForce < minImpactForce) return;

        if (collisionAudioSource != null && collisionClip != null)
        {
            float volume = Mathf.Clamp01(impactForce / maxImpactForce);
            collisionAudioSource.PlayOneShot(collisionClip, volume);
        }
    }

    void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        StopAllSounds();
    }

    void StopAllSounds()
    {
        if (engineAudioSource != null)
        {
            engineAudioSource.Stop();
            engineAudioSource.pitch = minPitch;
        }
        if (collisionAudioSource != null)
            collisionAudioSource.Stop();
        if (driftAudioSource != null)
            driftAudioSource.Stop();
    }

    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        StopAllSounds();
    }

    void OnDestroy()
    {
        if (reporter != null)
            reporter.OnCollisionEnterEvent -= HandleCollision;
    }
}