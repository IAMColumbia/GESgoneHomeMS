using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryMenu : MonoBehaviour
{
    [Tooltip("The button player presses to toggle inventory")]
    [SerializeField] private InputActionReference inventoryAction;
  private CanvasGroup canvasGroup;
    private bool isOpen = false; 

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
   Close();
    }
     void OnEnable()
    {
        inventoryAction.action.performed += OnInventoryPerformed;
    }
    private void OnDisable()
    {
        inventoryAction.action.performed -= OnInventoryPerformed;
    }
    private void OnInventoryPerformed(InputAction.CallbackContext callbackContext)
    {
     if (isOpen) {Close(); }
     else {Open(); }
    }

    private void Open()
    {
        canvasGroup.alpha = 1;
        canvasGroup.interactable= true;
        canvasGroup.blocksRaycasts = true;
        isOpen = true;
    }


    private void Close()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        isOpen = false;
    }
}
