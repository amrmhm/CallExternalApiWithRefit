

using CallExternalApi.Contract.Auth;
using CallExternalApi.Contract.Filter;
using CallExternalApi.Contract.Role;
using System.Collections;
using System.ComponentModel.Design.Serialization;

namespace CallExternalApi.Clients.SurveyBasket;

//[Headers("x-api-key:YourSuperSecretApiKey1234")]
public interface ISurveyBasketClient
{
    [Get("/api/polls")]
    Task<IEnumerable<ResponsePoll>> GetPolls();

    [Get("/api/polls/{id}")]
    Task<ResponsePoll> GetPollById(int id);

    [Get("/api/polls/{id}/questions")]
    Task<object> GetQuestion(int id, [Query(".","filter")] RequestFilter filter);

    [Get("/api/roles")]
    Task<IEnumerable<ResponseRole>> GetRoles([AliasAs("includeDelete")] bool include);

    [Post("/auth")]
    Task<ResponseAuth> AuthToken([Body]LoginRequest request);

    [Post("/api/polls")]
    Task<object> CreatePolls([Body] RequestPoll request);

    [Put("/api/polls/{id}")]
    Task UpdatePolls(int id ,[Body] RequestPoll request);

    [Delete("/api/polls/{id}")]
    Task DeletePolls(int id );
}
