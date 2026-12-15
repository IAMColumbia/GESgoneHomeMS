using UnityEngine;

public class lockedDoor : Door
{
    [SerializeField] private ItemData key;
    [SerializeField] private string lockedDisplayText;
    [SerializeField] private bool Consumer = false;
    /* public override string DisplayName
     {
         get
         {
             if (isLocked)
                 return lockedDisplayText;
             else
                 return base.DisplayName;
         }
     }*/

    public override string DisplayName => isLocked ? lockedDisplayText : displayName;
    private bool isLocked = true;
    private string displayText;
    protected override void Start()
    {
        base.Start();   
        displayText = DisplayName;

    }
    protected override void DoInteract(playerInteractor PlayerInteractor)
    {
        if (isLocked)
            {
                        
            
            
            }
            else
            { 
                base.DoInteract(PlayerInteractor);
            }


            
    }
}
