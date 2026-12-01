using UnityEngine;

public class ItemPickup : Interactable
{
    [SerializeField] private ItemData itemData;
     void Start()
    {
         DisplayName = "Pick up " + itemData.displayName;
    }
    protected override void DoInteract(playerInteractor PlayerInteractor)
    {
        base.DoInteract(PlayerInteractor);
        PlayerInventory inventory = PlayerInteractor.GetComponent<PlayerInventory>();
        inventory.Items.Add(this.itemData);
        Destroy(this.gameObject);
    }

}
