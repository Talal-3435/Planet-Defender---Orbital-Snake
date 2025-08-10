using System;
using UnityEngine;

namespace Game_Systems.ServiceLocator
{
    public abstract class ServiceScope : MonoBehaviour,IServiceScope
    {
        private IServiceLocator locator;

        // protected ServiceScope(IServiceLocator locator = null)
        // {
        //     this.locator = locator ?? new ServiceLocator();
        //     Config(this.locator);
        // }
        private void Awake()
        {
            locator = new ServiceLocator();
            Config(locator);
        }

        protected abstract void Config(IServiceLocator locator);

        public bool TryGetService<T>(out object service, string id = "")
        {
            try
            {
                service = locator.Get<T>(id);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                service = default;
                return false;
            }
        }

        public T GetService<T>(string id = "")
        {
            try
            {
                return locator.Get<T>(id);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                return default;
            }
        }
    }
}