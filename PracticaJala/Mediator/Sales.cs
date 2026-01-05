namespace PracticaJala.Mediator
{
    // CONCRETE COMPONENTS
    public class Sales : WarehouseComponent
    {
        public void CreateOrder(string product, int quantity, string customer)
        {
            Console.WriteLine($"Ventas: Nueva orden de {customer} - {quantity} {product}");
            mediator.Notify(this, "NEW_ORDER", new { Product = product, Quantity = quantity, Customer = customer });
        }

        public void ConfirmOrder(string customer, decimal total)
        {
            Console.WriteLine($"Ventas: Orden de {customer} confirmada - Total: ${total}");
        }
    }
}
