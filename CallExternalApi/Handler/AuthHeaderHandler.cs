using CallExternalApi.Clients.SurveyBasket;
using System.Net.Http.Headers;

namespace CallExternalApi.Handler;

public class AuthHeaderHandler(IAuthTokenService authTokenService) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var result = await authTokenService.GetTokenAsync();
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", result.Token);
        return await base.SendAsync(request, cancellationToken);
    }
}
