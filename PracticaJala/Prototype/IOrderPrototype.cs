namespace PracticaJala.Prototype
{
    public interface IOrderPrototype
    {
        IOrderPrototype Clone();
        void DisplayOrder();
    }
}
