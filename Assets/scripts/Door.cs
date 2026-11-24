using UnityEngine;

public class Door : Interactable
{
    private Animator animator;
    private const string isOpen = "DoorOpen";
    public bool doorOpen;
    void Start()
    {
        animator = GetComponentInParent<Animator>();
        animator.SetBool(isOpen, doorOpen);
    }
    public override void Interact()
    {

        base.Interact();
        doorOpen = !doorOpen;
        animator.SetBool(isOpen, doorOpen);
    }
}
