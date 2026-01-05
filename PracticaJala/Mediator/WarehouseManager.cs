namespace PracticaJala.Mediator
{
    // CONCRETE MEDIATOR
    public class WarehouseManager : IWarehouseMediator
    {
        private Inventory inventory;
        private Sales sales;
        private Purchasing purchasing;
        private Billing billing;

        public WarehouseManager(
            Inventory inventory,
            Sales sales,
            Purchasing purchasing,
            Billing billing)
        {
            this.inventory = inventory;
            this.sales = sales;
            this.purchasing = purchasing;
            this.billing = billing;

            this.inventory.SetMediator(this);
            this.sales.SetMediator(this);
            this.purchasing.SetMediator(this);
            this.billing.SetMediator(this);
        }

        public void Notify(object sender, string eventType, object data = null)
        {
            Console.WriteLine($"\nMediador: Procesando evento '{eventType}'");

            switch (eventType)
            {
                case "NEW_ORDER":
                    var orderData = (dynamic)data;
                    string product = orderData.Product;
                    int quantity = orderData.Quantity;
                    string customer = orderData.Customer;

                    bool available = inventory.CheckStock(product, quantity);

                    if (available)
                    {
                        decimal total = billing.CalculatePrice(product, quantity);
                        sales.ConfirmOrder(customer, total);
                    }
                    break;

                case "OUT_OF_STOCK":
                    string outOfStockProduct = (string)data;
                    purchasing.OrderFromSupplier(outOfStockProduct, 20);
                    break;

                case "SUPPLIER_ORDERED":
                    var supplyData = (dynamic)data;
                    inventory.UpdateStock(supplyData.Product, supplyData.Quantity);
                    break;
            }
        }
    }
}
