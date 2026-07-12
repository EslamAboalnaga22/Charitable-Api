using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Core.Interfaces.Caching
{
    public interface IInMemeoryService
    {
        T GetData<T>(string key);
        bool SetData<T>(string key, T value, DateTimeOffset expireTime);
    }
}
