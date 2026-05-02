using Microsoft.Extensions.Caching.Memory;

namespace CatalogApi.Services;

public class CacheService(IMemoryCache memoryCache) : ICacheService
{
	readonly IMemoryCache _cache =  memoryCache;

	public Task<T?> GetAsync<T>(string key)
	{
		_cache.TryGetValue(key, out var value);
		return Task.FromResult((T?)value);
	}

	public Task SetAsync<T>(string key, T value, int expirationInMinutes, CacheItemPriority priority =  CacheItemPriority.Normal)
	{
		var options = new MemoryCacheEntryOptions()
		{
			Priority = priority,
			AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(expirationInMinutes),
		};

		_cache.Set(key, value, options);
		return Task.CompletedTask;
	}

	public Task RemoveAsync(string key)
	{
		_cache.Remove(key);
		return Task.CompletedTask;
	}
}
