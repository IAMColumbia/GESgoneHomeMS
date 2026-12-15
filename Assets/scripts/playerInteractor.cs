using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerInteractor : MonoBehaviour
{
    //vada vada
    public float interactDistance = 5;
    public InputActionReference interactAction;
    public LayerMask interactableLayers;

    public Interactable currentLookedAt;

  
    public PlayerInventory playerInventory;
    public PlayerInventory PlayerInventory => playerInventory;
    public Interactable CurrentLookedAt => currentLookedAt;
     void Start()
    {
        playerInventory = GetComponent<PlayerInventory>();
    }
    private void OnEnable()
    {
        interactAction.action.performed += OnInteractPerformed;
    }
     void OnDisable()
    {
        interactAction.action.performed -= OnInteractPerformed;
    }
    private void Update()
    {
        Transform camP = Camera.main.transform;
        RaycastHit raycastHitInfo;
        bool didRaycast =
            Physics.Raycast(camP.position, camP.forward, out raycastHitInfo, interactDistance, interactableLayers);
            //hysics.Raycast(Camera.main.transform.position, Camera.main.transform.forward,interactDistance);
            //(Camera.main.transform.position, Camera.main.transform.forward * interactDistance);
        Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * interactDistance, Color.red);
        if (didRaycast)
        {
            GameObject hitObject = raycastHitInfo.collider.gameObject;
   
            Interactable interactable = hitObject.GetComponent<Interactable>();

            if (interactable != null && interactable.enabled && interactable.CanInteract)
            {
                currentLookedAt = interactable;
            }
            else currentLookedAt = null;
        }
        else currentLookedAt = null;


    }
    private void OnInteractPerformed(InputAction.CallbackContext callbackContext) 
    {
        //Debug.Log("I button pressed");
        if (currentLookedAt != null)
        {
            currentLookedAt.Interact(this);
        }
    }
}
