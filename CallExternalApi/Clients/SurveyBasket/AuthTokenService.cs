using CallExternalApi.Contract.Auth;
using CallExternalApi.Setting;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace CallExternalApi.Clients.SurveyBasket;

public class AuthTokenService(IOptions<SurveyBasketSetting> options ,IMemoryCache memoryCache ) : IAuthTokenService
{
    private readonly SurveyBasketSetting _options = options.Value;
    private readonly IMemoryCache _memoryCache = memoryCache;
    private const string _cachePefix = "SurveyBasketToken";

  
    public async Task<ResponseAuth> GetTokenAsync()
    {
       

        var httpClient = new HttpClient
        {
            BaseAddress = new Uri(_options.BaseAddress)
        };

        var cacheKey = $"{_cachePefix}-{_options.Email}";

        if (_memoryCache.TryGetValue(cacheKey, out ResponseAuth? cache))
            if (cache!.Expire <= DateTime.Now)
                _memoryCache.Remove(cacheKey);

        var token = await _memoryCache.GetOrCreateAsync(
            cacheKey,
           async cacheEntry =>
           
            {
                cacheEntry.SlidingExpiration = TimeSpan.FromMinutes(5);
                var response = await httpClient.PostAsJsonAsync("/Auth", new
                {
                    email = _options.Email,
                    password = _options.Password
                });
                return await response!.Content.ReadFromJsonAsync<ResponseAuth>();
            });

        return token! ??
         throw new InvalidOperationException("Failed To Deseralized ResponseAuth"); ;

       ;
    }
}
