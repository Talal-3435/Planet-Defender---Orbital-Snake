namespace Game_Systems.ServiceLocator
{
    public interface IServiceLocator
    {
        public bool Register<T>(T type, string id = "");
        public bool UnRegister<T>(T service, string id = "");
        public T Get<T>( string id = "");
    }
}