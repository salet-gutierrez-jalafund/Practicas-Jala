namespace PracticaJala.Mediator
{
    // CONCRETE COMPONENTS
    public class Billing : WarehouseComponent
    {
        public decimal CalculatePrice(string product, int quantity)
        {
            var prices = new Dictionary<string, decimal>
        {
            {"LAPTOP", 800},
            {"MOUSE", 25}
        };

            decimal price = prices.ContainsKey(product) ? prices[product] * quantity : 0;
            Console.WriteLine($"Facturación: ${price} por {quantity} {product}");
            return price;
        }
    }
}
