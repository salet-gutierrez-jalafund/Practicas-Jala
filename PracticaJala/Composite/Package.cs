namespace PracticaJala.Composite
{
    public class Package : IInventoryComponent
    {
        public string Name { get; }
        private List<IInventoryComponent> components = new List<IInventoryComponent>();

        public Package(string name)
        {
            Name = name;
        }

        public void Add(IInventoryComponent component)
        {
            components.Add(component);
        }

        public void Remove(IInventoryComponent component)
        {
            components.Remove(component);
        }

        public decimal GetPrice()
        {
            decimal total = 0;
            foreach (var component in components)
            {
                total += component.GetPrice();
            }
            return total;
        }

        public void Display(int depth = 0)
        {
            string indent = new string('-', depth * 2);
            Console.WriteLine($"{indent}PAQUETE: {Name} (Total: ${GetPrice()})");

            foreach (var component in components)
            {
                component.Display(depth + 1);
            }
        }
    }
}
