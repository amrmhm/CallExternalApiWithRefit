using CallExternalApi.Contract.Auth;

namespace CallExternalApi.Clients.SurveyBasket;

public interface IAuthTokenService
{

    Task<ResponseAuth> GetTokenAsync();
}
