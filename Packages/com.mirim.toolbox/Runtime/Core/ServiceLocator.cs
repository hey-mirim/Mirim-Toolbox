using System;
using System.Collections.Generic;

namespace Mirim.Toolbox.Core
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> m_services = new Dictionary<Type, object>();

        public static void Register<T>(T p_service)
        {
            Type l_type = typeof(T);
            if (!m_services.ContainsKey(l_type))
            {
                m_services.Add(l_type, p_service);
            }
        }

        public static T Get<T>()
        {
            Type l_type = typeof(T);
            if (m_services.ContainsKey(l_type))
            {
                return (T)m_services[l_type];
            }

            throw new Exception($"Service {l_type} not registered.");
        }

        public static bool TryGet<T>(out T p_service)
        {
            if (m_services.TryGetValue(typeof(T), out object l_service))
            {
                p_service = (T)l_service;
                return true;
            }

            p_service = default;
            return false;
        }

        public static bool IsRegistered<T>() => m_services.ContainsKey(typeof(T));

        public static void Clear()
        {
            m_services.Clear();
        }
    }
}
