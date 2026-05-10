using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image icon;

    private ItemData item;

    public void AdicionarItem(ItemData novoItem)
    {
        item = novoItem;

        icon.sprite = item.icon;

        icon.enabled = true;
    }
}
