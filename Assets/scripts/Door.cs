using UnityEngine;

public class Door : Interactable
{
    private Animator animator;
    private const string isOpen = "DoorOpen";
    public bool doorOpen;
    protected virtual void  Start()
    {
        animator = GetComponentInParent<Animator>();
        animator.SetBool(isOpen, doorOpen);
    }
    protected override void DoInteract(playerInteractor PlayerInteractor)
    {

        base.DoInteract(PlayerInteractor);
        doorOpen = !doorOpen; 
        animator.SetBool(isOpen, doorOpen);
    }
}
