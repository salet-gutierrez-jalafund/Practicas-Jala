namespace PracticaJala.Composite
{
    public class Product : IInventoryComponent
    {
        public string Name { get; }
        private decimal price;

        public Product(string name, decimal price)
        {
            Name = name;
            this.price = price;
        }

        public decimal GetPrice()
        {
            return price;
        }

        public void Display(int depth = 0)
        {
            string indent = new string('-', depth * 2);
            Console.WriteLine($"{indent}Producto: {Name} - ${price}");
        }
    }
}
