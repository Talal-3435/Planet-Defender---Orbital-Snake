using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

namespace Game_Systems.ServiceLocator
{
    public class ServiceLocator : IServiceLocator
    {
        private readonly ConcurrentDictionary<KeyValuePair<string, Type>, object> services = new();

        public bool Register<T>(T service, string id = "")
        {
            KeyValuePair<string, Type> pair = new KeyValuePair<string, Type>(id, typeof(T));
            if (services.ContainsKey(pair))
            {
                throw new Exception("service " + typeof(T) + " already exists with id= " + id);
            }

            return services.TryAdd(pair, service);
        }

        public bool UnRegister<T>(T service, string id = "")
        {
            KeyValuePair<string, Type> pair = new KeyValuePair<string, Type>(id, typeof(T));
            return services.TryRemove(pair, out _);
        }

        public T Get<T>(string id = "")
        {
            if (services.TryGetValue(new KeyValuePair<string, Type>(id, typeof(T)), out var foundObj))
            {
                return (T)foundObj;
            }

            throw new Exception("service " + typeof(T) + " not found against id= " + id);
        }
    }
}