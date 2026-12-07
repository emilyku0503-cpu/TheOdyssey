using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class ShipMastFall : MonoBehaviour
{
    [Header("Fall Settings")]
    [SerializeField] private float fallAngle = 90f;
    [SerializeField] private float fallDuration = 1.5f;
    [SerializeField] private float fallDelay = 0.3f;
    [SerializeField] private bool fallOnStart = true;
    [Header("Impact Effects")]
    [SerializeField] private UnityEvent onImpact;

    private bool hasFallen;

    private void Start()
    {
        if (fallOnStart)
            Fall();
    }

    public void Fall()
    {
        if (hasFallen) return;

        hasFallen = true;
        StartCoroutine(FallRoutine());
    }

    private IEnumerator FallRoutine()
    {
        yield return new WaitForSeconds(fallDelay);

        Quaternion startRotation = transform.localRotation;

        Quaternion endRotation =
            startRotation * Quaternion.Euler(fallAngle, 0f, 0f);

        float elapsed = 0f;

        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / fallDuration);

            transform.localRotation = Quaternion.Slerp(
                startRotation,
                endRotation,
                t * t
            );

            yield return null;
        }

        transform.localRotation = endRotation;
        onImpact?.Invoke();
    }
}