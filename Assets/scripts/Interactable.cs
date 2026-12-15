using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class Interactable : MonoBehaviour
{
    [FormerlySerializedAs("displayName")]
    [SerializeField] protected private string displayName = "Interactable";
 
    [SerializeField] private bool isReusable = true;

    public virtual string GetDisplayName(playerInteractor PlayerInteractor)
    {
        return displayName;
    }
    private bool hasBeenUsed;
    public bool CanInteract => isReusable || !hasBeenUsed;
    public void Interact(playerInteractor PlayerInteractor)
    { if (hasBeenUsed && !isReusable)
        {
            return;
        }
      
        hasBeenUsed = true;
        DoInteract(PlayerInteractor);
    }
    protected virtual void DoInteract(playerInteractor PlayerInteractor)
    {
        
    }


}
