namespace PracticaJala.Mediator
{
    // MEDIATOR INTERFACE
    public interface IWarehouseMediator
    {
        void Notify(object sender, string eventType, object data = null);
    }
}
