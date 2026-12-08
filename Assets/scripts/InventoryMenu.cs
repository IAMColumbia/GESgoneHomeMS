using TMPro;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryMenu : MonoBehaviour
{
    [SerializeField] private Image selectedItemImage;
    [SerializeField] private TMP_Text selectedItemDesc;

    [Tooltip("The button player presses to toggle inventory")]
    [SerializeField] private InputActionReference inventoryAction;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private itemSlot  itemSlotPrefab;
    [SerializeField] private Transform itemListPanel;
    [SerializeField] private Behaviour[] compentsToDisable;
    private CanvasGroup canvasGroup;
    private bool isOpen;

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
    private void RefreshIventory()
    {
        foreach (Transform child in itemListPanel)
        {
            Destroy(child.gameObject);
        }
        foreach (ItemData itemdata in playerInventory.Items)
       {//itemdata names are swapped, why? idk
           itemSlot ItemSlot = Instantiate(itemSlotPrefab, itemListPanel);
            ItemSlot.Setup(itemdata,this);
        }
        if (playerInventory.Items.Count > 0)
        {
            ShowItemDetails(playerInventory.Items[0]);
        }
        else ShowEmptyMenu();
    }
    public void ShowItemDetails(ItemData selectedItemData)
    {
        selectedItemImage.gameObject.SetActive(true);
        selectedItemImage.sprite = selectedItemData.icon;
        selectedItemDesc.text = selectedItemData.description;
    }
    private void ShowEmptyMenu()
    {
        selectedItemImage.sprite = null;
        selectedItemImage.gameObject.SetActive(false);
        selectedItemDesc.text = "";
    }

    private void Open()
    {
        RefreshIventory();

        canvasGroup.alpha = 1;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        isOpen = true;
        foreach (Behaviour behaviour in compentsToDisable)
        {
            behaviour.enabled = false;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    private void Close()
    {
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        isOpen = false;
        foreach (Behaviour behaviour in compentsToDisable)
        {
        behaviour.enabled = true;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
 


    private void OnInventoryPerformed(InputAction.CallbackContext callbackContext)
    {
     if (isOpen) 
        Close(); 
     else
        Open(); 
    }

   
}
