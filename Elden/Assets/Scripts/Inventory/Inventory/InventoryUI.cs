using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class InventoryUI : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] GameObject inventoryGO;
    [SerializeField] GameObject inventorySlotsGrid;
    InventorySlotUI[] inventorySlots;
    [SerializeField] InputActionReference _inventory;


    private void Awake()
    {
        inventorySlots = inventorySlotsGrid.GetComponentsInChildren<InventorySlotUI>();
    }
    void Start()
    {
        inventoryGO.SetActive(false);
    }

    void Update()
    {
        if(_inventory.action.triggered)
        {
            Cursor.visible = !Cursor.visible;
            Cursor.lockState = true ? CursorLockMode.Confined : CursorLockMode.Locked;
            
            bool inventoryVisible = inventoryGO.activeInHierarchy;
            inventoryGO.SetActive(!inventoryVisible);
            if(inventoryVisible == false)
            {
                ImvemtoryOpened();
            }
        }
    }

    private void ImvemtoryOpened()
    {
        var items = InventoryManager.instance.inventory;
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            bool isEmpty = i >= items.Count;
            inventorySlots[i].Initialize(isEmpty ? null : items[i]);
        }
    }
}
