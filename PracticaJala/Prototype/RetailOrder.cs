namespace PracticaJala.Prototype
{
    public class RetailOrder : IOrderPrototype
    {
        private string orderNumber;
        private string customerName;
        private List<string> products;
        private const string orderType = "RETAIL";
        private const double discount = 0.05;
        private const string paymentMethod = "CASH";

        // Constructor por defecto
        public RetailOrder()
        {
            products = new List<string>();
            products.Add("Default Retail Product");
        }

        public IOrderPrototype Clone()
        {
            RetailOrder clone = new RetailOrder();

            // Copiar valores
            clone.orderNumber = this.orderNumber;
            clone.customerName = this.customerName;

            // Clonación profunda de la lista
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
            Console.WriteLine("=== RETAIL ORDER ===");
            Console.WriteLine($"Order #: {orderNumber}");
            Console.WriteLine($"Customer: {customerName}");
            Console.WriteLine($"Products: [{string.Join(", ", products)}]");
            Console.WriteLine($"Discount: {discount * 100}%");
            Console.WriteLine($"Payment: {paymentMethod}");
        }
    }
}
