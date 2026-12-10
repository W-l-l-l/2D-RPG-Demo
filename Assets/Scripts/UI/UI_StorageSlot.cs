using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class UI_StorageSlot : UI_ItemSlot
{
    private Inventory_Storage storage;

    public enum StorageSlotType { SrorageSlot,PlayerInvenotySlot}

    public StorageSlotType slotType;
    public void SetStorage(Inventory_Storage storage)
    {
        this.storage = storage;
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (itemInSlot == null)
            return;

        bool transferFullStack = Input.GetKey(KeyCode.LeftControl);

        if (slotType == StorageSlotType.SrorageSlot)
            storage.FromStorageToPlayer(itemInSlot,transferFullStack);

        if (slotType == StorageSlotType.PlayerInvenotySlot)
            storage.FromPlayerToStorage(itemInSlot, transferFullStack);

        ui.itemToolTip.ShowToolTip(false, null);
    }
}
