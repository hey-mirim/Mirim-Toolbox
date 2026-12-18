using System;

namespace Mirim.Toolbox.Core
{
    public class ManagersNotifier : Singleton<ManagersNotifier>
    {
        public Action<Type> OnManagerSpawned;
        public Action<Type> OnManagerDespawned;

        public void NotifyManagerSpawned(Type p_class) => OnManagerSpawned?.Invoke(p_class);
        public void NotifyManagerDespawned(Type p_class) => OnManagerDespawned?.Invoke(p_class);

    }
}
