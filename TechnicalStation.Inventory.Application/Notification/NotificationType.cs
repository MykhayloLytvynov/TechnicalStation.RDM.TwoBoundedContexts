namespace TechnicalStation.Inventory.Application.Notification
{
    public enum NotificationType
    {
        CreateSupplier,
        DeleteSupplier,
        UpdateSupplierAddress,
        UpdateSupplier,
        UpdateSupplierEmail,
        UpdateSupplierPhoneNumber,
        UpdateSupplierWebsite,

        ActivatePart,
        CreatePart,
        DeactivatePart,
        DeletePart,
        UpdatePart,
        UpdatePartOptimalStockLevel,
        UpdatePartReorderThreshold,
        UpdatePartSku,
        CreateSupplyItem,
        DeleteSupplyItem,
        UpdateSupplyItem,
        CreateSupply,
        PartiallyReceiveSupply,
        ScheduleSupply,
        UpdateSupplyInvoiceNumber,
        ReceiveSupplyItemQuantity,
        CancelSupply,
        UpdateSupply,
        ReceiveSupply,
        DeleteSupply,

        ActivateLocation,
        CreateLocation,
        DeactivateLocation,
        DeleteLocation,
        UpdateLocationCode,
        UpdateLocation,

        //StockLevel
        ConsumeReserved,
        CreateStockLevel,
        DecreaseStock,
        DeleteStockLevel,
        IncreaseStock,
        ReleaseReservation,
        ReserveStock,
        TransferStock,
        UpdateStockLevel,

        //InventoryTransaction
        CreateInventoryTransaction,
        DeleteInventoryTransaction,
        MarkAsFailedInventoryTransaction,
        UpdateInventoryTransaction,
        ReverseInventoryTransaction,
        LinkToWorkInventoryTransaction
    }
}
