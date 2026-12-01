using UnityEngine;
using UnityEngine.Events;

public class Interactabletrigger : Interactable
{
    [SerializeField] private UnityEvent onInteractedWith;
    protected override void DoInteract(playerInteractor PlayerInteractor)
    {
        base.DoInteract(PlayerInteractor);
        onInteractedWith?.Invoke();
    }
}
