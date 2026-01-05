namespace PracticaJala.Mediator
{
    // CONCRETE COMPONENTS
    public class Purchasing : WarehouseComponent
    {
        public void OrderFromSupplier(string product, int quantity)
        {
            Console.WriteLine($"Compras: Ordenando {quantity} {product} del proveedor");
            mediator.Notify(this, "SUPPLIER_ORDERED", new { Product = product, Quantity = quantity });
        }
    }
}
