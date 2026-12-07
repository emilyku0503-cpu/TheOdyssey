using UnityEngine;

public class MastTrigger : MonoBehaviour
{
    [SerializeField] private ShipMastFall shipMast;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            shipMast.Fall();
        }
    }
}