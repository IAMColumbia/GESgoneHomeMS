using UnityEngine;

public class ItemPickup : Interactable
{
    public string DescriptionText = "text";
    protected override void DoInteract(playerInteractor PlayerInteractor)
    {
        base.DoInteract(PlayerInteractor);
        PlayerInventory inventory = PlayerInteractor.GetComponent<PlayerInventory>();
        inventory.Items.Add(this);
        Destroy(this.gameObject);
    }
}
