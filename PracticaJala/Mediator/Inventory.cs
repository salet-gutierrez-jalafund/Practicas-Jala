namespace PracticaJala.Mediator
{
    // CONCRETE COMPONENTS
    public class Inventory : WarehouseComponent
    {
        private Dictionary<string, int> stock = new Dictionary<string, int>
    {
        {"LAPTOP", 10},
        {"MOUSE", 50}
    };

        public bool CheckStock(string product, int quantity)
        {
            if (stock.ContainsKey(product) && stock[product] >= quantity)
            {
                Console.WriteLine($"Inventario: {quantity} {product} disponibles");
                return true;
            }

            Console.WriteLine($"Inventario: {product} agotado");
            mediator.Notify(this, "OUT_OF_STOCK", product);
            return false;
        }

        public void UpdateStock(string product, int quantity)
        {
            if (!stock.ContainsKey(product))
                stock[product] = 0;

            stock[product] += quantity;
            Console.WriteLine($"Inventario: {product} ahora tiene {stock[product]} unidades");
        }
    }
}
