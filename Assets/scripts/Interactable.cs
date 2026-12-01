using System.Diagnostics;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string DisplayName = "Interactable";

    [SerializeField] private bool isReusable = true;

    private bool hasBeenUsed;
    public bool CanInteract => isReusable || !hasBeenUsed;
    public void Interact()
    { if (hasBeenUsed && !isReusable)
        {
            return;
        }
      
        hasBeenUsed = true;
        DoInteract();
    }
    protected virtual void DoInteract()
    {
        
    }


}
