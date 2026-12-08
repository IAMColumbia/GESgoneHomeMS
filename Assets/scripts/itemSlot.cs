using System.Reflection.Emit;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class itemSlot : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] Button button;
    [SerializeField] ItemData itemData;

    public void Setup(ItemData itemData, InventoryMenu inventoryMenu)
    {
        
        label.text = itemData.displayName;
        button.onClick.AddListener( () => inventoryMenu.ShowItemDetails(itemData));//(;
    }
}
