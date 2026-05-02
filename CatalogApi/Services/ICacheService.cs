using Microsoft.Extensions.Caching.Memory;

namespace CatalogApi.Services;

public interface ICacheService
{
	Task<T?> GetAsync<T>(string key);
	Task SetAsync<T>(string key, T value, int expirationInMinutes, CacheItemPriority priority =  CacheItemPriority.Normal);
	Task RemoveAsync(string key);
}
