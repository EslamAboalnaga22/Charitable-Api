using CheritableApi_CleanArch_CQRS.Core.Interfaces.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace CheritableApi_CleanArch_CQRS.Infrastructure.Services.Caching
{
    public class InMemoryService(IMemoryCache memoryCache) : IInMemeoryService
    {
        private readonly IMemoryCache _memoryCache = memoryCache;   
        public T GetData<T>(string key)
        {
            T item = (T) _memoryCache.Get(key);
            return item;
        }

        public bool SetData<T>(string key, T value, DateTimeOffset expireTime)
        {
            if(!string.IsNullOrEmpty(key))
            {
                _memoryCache.Set(key, value, expireTime);
                return true;
            }
            else
                return false;
        }
    }
}
