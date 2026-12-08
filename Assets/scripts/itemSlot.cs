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

    public void Setup(ItemData itemData)
    {
        this.itemData = itemData;
        label.text = itemData.displayName;
    }
}
