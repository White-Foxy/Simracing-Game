using UnityEngine;
using UnityEngine.InputSystem;

public class CarAudioController : MonoBehaviour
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

    [Header("Collision Settings")]
    public float minImpactForce = 3f;
    public float maxImpactForce = 20f;

    private Rigidbody rb;
    private bool isOwner = false;
    private bool usingAccelerateClip = false;
    private CollisionReporter reporter;

    void Start()
    {
        StartCoroutine(InitWithDelay());
    }

    private System.Collections.IEnumerator InitWithDelay()
    {
        yield return new WaitForSeconds(0.3f);

        // NetworkObject vom Parent (Avendator) oder Sibling (Car) finden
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
            yield break;
        }

        // Rigidbody über gemeinsamen Parent suchen (Car ist Sibling)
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

        // CollisionReporter auf Car-Objekt (mit Rigidbody) registrieren
        reporter = rb.gameObject.GetComponent<CollisionReporter>();
        if (reporter == null)
            reporter = rb.gameObject.AddComponent<CollisionReporter>();
        reporter.OnCollisionEnterEvent += HandleCollision;

        Debug.Log("[Audio] Erfolgreich initialisiert!");
    }

    void Update()
    {
        if (!isOwner || rb == null) return;
        // Wenn Objekt deaktiviert wird, sofort stoppen
        if (!gameObject.activeInHierarchy) return;


        float currentSpeed = rb.linearVelocity.magnitude;
        float speedRatio = Mathf.Clamp01(currentSpeed / 44f);

        // Input genauso wie AdvancedCarController
        Keyboard keyboard = Keyboard.current;
        bool isAccelerating = keyboard != null &&
            (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ||
             keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed);

        UpdateEngineSound(speedRatio, isAccelerating);
    }

    void UpdateEngineSound(float speedRatio, bool isAccelerating)
    {
        if (engineAudioSource == null) return;

        // Clip wechseln nur wenn nötig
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

        // Pitch und Volume immer aktualisieren
        engineAudioSource.pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
        engineAudioSource.volume = Mathf.Lerp(minVolume, maxVolume, speedRatio);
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

    void OnDestroy()
    {
        if (reporter != null)
            reporter.OnCollisionEnterEvent -= HandleCollision;
    }

    void OnEnable()
    {
        // Scene-Wechsel erkennen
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
    }

    void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        StopAllSounds();
    }
}