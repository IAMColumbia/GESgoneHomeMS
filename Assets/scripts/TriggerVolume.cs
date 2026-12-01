using UnityEngine;
using UnityEngine.Events;

public class TriggerVolume : MonoBehaviour
{
    [SerializeField] private bool canTriggerMultiple = true;
    [SerializeField] private UnityEvent playerEnter;
    private bool hasTriggered = false;
    void OnTriggerEnter(Collider other)
    { if (other.CompareTag("Player"))
        {
            if (!canTriggerMultiple && hasTriggered)
            {
                return;
            }
            playerEnter?.Invoke();
            hasTriggered = true;
        }
    }

}

