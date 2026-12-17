using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    public List<InventorySlot> inventory = new List<InventorySlot>();

    private void Awake()
    {
        instance = this;
    }

    public void AddItem(Item newItem)
    {
        for(int i = 0; i < inventory.Count; i++)
        {
            if (inventory[i].item == newItem && inventory[i].item.stackable)
            {
                inventory[i].count++;
                return;
            }
        }
        inventory.Add(new InventorySlot(newItem));
    }
}
