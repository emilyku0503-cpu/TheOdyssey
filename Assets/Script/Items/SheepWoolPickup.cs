using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using TMPro;

// 양털: 먹으면 모든 키클롭스의 손이 잠시(기본 5초) 공격을 멈춘다. 화면 위쪽에 남은 시간 표시.
public class SheepWoolPickup : MonoBehaviour
{
    [SerializeField] private float stopSeconds = 5f;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioMixerGroup masterMixerGroup;
    [SerializeField] private string message = "The Cyclops is soothed";

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player")) return;
        collected = true;

        foreach (var hand in FindObjectsByType<CyclopsHandSlam>(FindObjectsSortMode.None))
            hand.Pause(stopSeconds);

        if (collectSound != null)
        {
            var go = new GameObject("WoolPickupSound");
            var src = go.AddComponent<AudioSource>();
            src.outputAudioMixerGroup = masterMixerGroup; src.clip = collectSound; src.spatialBlend = 0f; src.Play();
            Destroy(go, collectSound.length);
        }

        // the countdown lives on its own object so this pickup can disappear right away
        var runner = new GameObject("Wool Countdown").AddComponent<WoolCountdown>();
        runner.Begin(message, stopSeconds);
        Destroy(gameObject);
    }

    private class WoolCountdown : MonoBehaviour
    {
        public void Begin(string msg, float seconds) => StartCoroutine(Run(msg, seconds));

        private IEnumerator Run(string msg, float seconds)
        {
            var canvas = FindFirstObjectByType<Canvas>();
            if (canvas == null) { Destroy(gameObject); yield break; }
            var go = new GameObject("Wool Message", typeof(RectTransform));
            go.transform.SetParent(canvas.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f); rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0, -60); rt.sizeDelta = new Vector2(1200, 90);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.alignment = TextAlignmentOptions.Center; t.fontSize = 46; t.fontStyle = FontStyles.Bold | FontStyles.Italic;
            t.color = new Color(0.97f, 0.95f, 0.88f); t.raycastTarget = false;
            var shadow = Resources.Load<Material>("Fonts & Materials/LiberationSans SDF - Drop Shadow");
            if (shadow != null) t.fontSharedMaterial = shadow;

            for (float left = seconds; left > 0f; left -= Time.deltaTime)
            {
                t.text = $"{msg}  <color=#FFD66B>{Mathf.CeilToInt(left)}</color>";
                t.alpha = Mathf.Clamp01(left * 2f);
                yield return null;
            }
            Destroy(go);
            Destroy(gameObject);
        }
    }
}
