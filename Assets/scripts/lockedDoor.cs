using UnityEngine;

public class lockedDoor : Door
{
    [SerializeField] private ItemData key;
    [SerializeField] private string lockedDisplayText;
    [SerializeField] private bool Consumer = false;

    protected override void Start()
    {
        base.Start();   
        DisplayName = lockedDisplayText;
    }

}
