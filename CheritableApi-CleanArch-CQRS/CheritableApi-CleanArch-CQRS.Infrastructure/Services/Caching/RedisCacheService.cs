using CheritableApi_CleanArch_CQRS.Core.Interfaces.Caching;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CheritableApi_CleanArch_CQRS.Infrastructure.Services.Caching
{
    public class RedisCacheService(IDistributedCache cache) : IRedisCacheService
    {
        private readonly IDistributedCache _cache = cache;
        public T? GetData<T>(string key)
        {
            var data = _cache.GetString(key);

            if (data is null)
                return default;

            return JsonSerializer.Deserialize<T>(data);
        }

        public void SetData<T>(string key, T value)
        {
            var options = new DistributedCacheEntryOptions()
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3),
            };

            _cache.SetString(key, JsonSerializer.Serialize(value), options);
        }
    }
}
