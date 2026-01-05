namespace PracticaJala.Prototype
{
    public class WholesaleOrder : IOrderPrototype
    {
        private string orderNumber;
        private string customerName;
        private List<string> products;
        private const string orderType = "WHOLESALE";
        private const double discount = 0.15;
        private const string paymentMethod = "TRANSFER_30_DAYS";

        // Constructor por defecto
        public WholesaleOrder()
        {
            products = new List<string>();
            products.Add("Default Wholesale Product");
        }

        public IOrderPrototype Clone()
        {
            WholesaleOrder clone = new WholesaleOrder();

            // Copiar valores
            clone.orderNumber = this.orderNumber;
            clone.customerName = this.customerName;

            clone.products = new List<string>(this.products);

            return clone;
        }

        // Métodos específicos
        public void SetCustomerName(string name)
        {
            customerName = name;
        }

        public void SetOrderNumber(string number)
        {
            orderNumber = number;
        }

        public void AddProduct(string product)
        {
            products.Add(product);
        }

        public void DisplayOrder()
        {
            Console.WriteLine("=== WHOLESALE ORDER ===");
            Console.WriteLine($"Order #: {orderNumber}");
            Console.WriteLine($"Customer: {customerName}");
            Console.WriteLine($"Products: [{string.Join(", ", products)}]");
            Console.WriteLine($"Discount: {discount * 100}%");
            Console.WriteLine($"Payment: {paymentMethod}");
        }
    }
}
