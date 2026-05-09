using System;
using System.Linq;
using System.Threading;
using Common.Application.Dal.Extensions;

namespace Common.Application.Dal
{
    using System.Collections.Concurrent;

    public class IdentityMap
    {
        private ConcurrentDictionary<Type, ConcurrentDictionary<int, object>> typePool = 
            new ConcurrentDictionary<Type, ConcurrentDictionary<int, object>>();

        private static readonly Lazy<IdentityMap> lazy = new Lazy<IdentityMap>(() => new IdentityMap());

        private ConcurrentDictionary<Type, ConcurrentBag<int>> lockedObjectPool =
            new ConcurrentDictionary<Type, ConcurrentBag<int>>();

        public static IdentityMap Instance  => lazy.Value;

        public void AddOrUpdateItem<T>(Int32 pID, T value) where T : class
        {
            Type type = typeof(T);
            ConcurrentDictionary<Int32, Object> collection;

            collection = this.typePool.GetOrAdd(type, new ConcurrentDictionary<int, object>());
            collection.AddOrUpdate(pID, value);
            return;
        }

        public bool RemoveItem<T>(Int32 id) where T : class
        {
            Type type = typeof(T);

            if (!this.typePool.ContainsKey(type))
                return false;

            if (!this.typePool[type].ContainsKey(id))
                return false;

            if (lockedObjectPool.ContainsKey(type) && lockedObjectPool[type].Contains(id))
            {
                this.FreeItem<T>(id);
            }

            return this.typePool[type].TryRemove(id);
        }

        public T GetItem<T>(Int32 id, bool withLocking = true) where T : class
        {
            try
            {
                Type type = typeof(T);

                if (withLocking)
                {
                    if (!lockedObjectPool.ContainsKey(type))
                    {
                        lockedObjectPool.AddOrUpdate(type, new ConcurrentBag<int>());
                    }

                    if (lockedObjectPool[type].Contains(id))
                    {
                        Thread.SpinWait(100);
                        if (lockedObjectPool[type].Contains(id))
                        {
                            throw new AccessViolationException($"Object {type.Name} (id:{id}) is busy.");
                        }
                    }

                    lockedObjectPool[type].Add(id);
                }

                return (T)this.typePool[type][id];
            }
            catch (AccessViolationException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void FreeItem<T>(Int32 id) where T : class
        {
            Type type = typeof(T);
            if (lockedObjectPool[type].Contains(id))
            {
                lockedObjectPool[type].TryTake(out id);
            }
        }

    }
}
