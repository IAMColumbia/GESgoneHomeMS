using UnityEngine;

public class lockedDoor : Door
{
    [SerializeField] private ItemData key;
    [SerializeField] private string lockedDisplayText;
    [SerializeField] private bool Consumer = false;


    public override string GetDisplayName(playerInteractor PlayerInteractor)
    {
        if (isLocked)
        {
            var inventory = PlayerInteractor.playerInventory;
            bool hasKey = inventory.Items.Contains(key);
if (hasKey)
                return $"Use {key.displayName}";
            else return lockedDisplayText;
        }
        return displayName;
    }
    public bool isLocked = true;
    private string displayText;
    protected override void Start()
    {
        base.Start();   
       

    }
    protected override void DoInteract(playerInteractor PlayerInteractor)
    {
        if (isLocked)
            {

            var inventory = PlayerInteractor.GetComponent<PlayerInventory>();
            bool hasKey = inventory.Items.Contains(key);
            if (hasKey)
            {
                isLocked = false;
                base.DoInteract(PlayerInteractor);
                if (Consumer)
                {
                    inventory.Items.Remove(key);
                }
            }


    
         
        }
            else
            { 
                base.DoInteract(PlayerInteractor);
            }


            
    }
}
