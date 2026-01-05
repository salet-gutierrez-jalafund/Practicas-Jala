namespace PracticaJala.Composite
{
    public interface IInventoryComponent
    {
        string Name { get; }
        decimal GetPrice();
        void Display(int depth = 0);
    }
}
