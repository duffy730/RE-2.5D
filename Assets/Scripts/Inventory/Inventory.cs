using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public List<ItemData> _itens = new List<ItemData>();

    public InventorySlot[] slots;
    
    public void AdicionarItem(ItemData item)
    {
        _itens.Add(item);

        AtualizarUI();
    }

    public void RemoverItem(ItemData item)
    {
        _itens.Remove(item);

        AtualizarUI();
    }

    void AtualizarUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < _itens.Count)
            {
                slots[i].AdicionarItem(_itens[i]);
            }
        }
    }
}
