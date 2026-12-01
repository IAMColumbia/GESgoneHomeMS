using UnityEngine;
using UnityEngine.Events;

public class Interactabletrigger : Interactable
{
    [SerializeField] private UnityEvent onInteractedWith;
    protected override void DoInteract()
    {
        base.DoInteract();
        onInteractedWith?.Invoke();
    }
}
