namespace Game_Systems.ServiceLocator
{
    public interface IServiceScope
    {
        public bool TryGetService<T>(out object obj ,string id="");
        public T GetService<T>(string id="");
    }
}