using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class Healer : MonoBehaviour
{
    [SerializeField] private int healAmount = 1;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioMixerGroup masterMixerGroup;
    [Tooltip("Pickup loudness multiplier. 2 gives the quiet recording a 6 dB boost.")]
    [SerializeField, Range(0f, 2f)] private float collectVolume = 2f;
    private bool isCollected;

    private void Start()
    {
        if (collectSound != null && collectSound.loadState == AudioDataLoadState.Unloaded)
            collectSound.LoadAudioData();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !other.CompareTag("Player")) return;
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null) return;
        isCollected = true;
        playerHealth.AddHealth(healAmount);

        // Remove the visible pickup immediately, but keep its coroutine alive while loading.
        foreach (Renderer itemRenderer in GetComponentsInChildren<Renderer>()) itemRenderer.enabled = false;
        foreach (Collider itemCollider in GetComponentsInChildren<Collider>()) itemCollider.enabled = false;
        foreach (Light itemLight in GetComponentsInChildren<Light>()) itemLight.enabled = false;
        StartCoroutine(PlayCollectSound(playerHealth));
    }

    private IEnumerator PlayCollectSound(PlayerHealth player)
    {
        if (collectSound != null)
        {
            if (collectSound.loadState == AudioDataLoadState.Unloaded) collectSound.LoadAudioData();
            float deadline = Time.realtimeSinceStartup + 5f;
            while (collectSound.loadState == AudioDataLoadState.Loading && Time.realtimeSinceStartup < deadline)
                yield return null;

            if (collectSound.loadState == AudioDataLoadState.Loaded)
            {
                GameObject soundObject = new GameObject("HealthPickupSound");
                AudioSource source = soundObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.outputAudioMixerGroup = masterMixerGroup;
                if (source.outputAudioMixerGroup == null && player != null)
                {
                    var controller = player.GetComponent<StarterAssets.ThirdPersonController>();
                    if (controller != null) source.outputAudioMixerGroup = controller.masterMixerGroup;
                }
                source.spatialBlend = 0f;
                source.dopplerLevel = 0f;
                source.priority = 64;
                source.PlayOneShot(collectSound, collectVolume);
                // Include a small margin for the audio output buffer.
                Destroy(soundObject, collectSound.length + 0.25f);
            }
            else Debug.LogWarning("Healer: could not load pickup audio: " + collectSound.name, this);
        }
        Destroy(gameObject);
    }
}
