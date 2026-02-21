//using CallExternalApi.Contract.Poll;
//using CallExternalApi.Setting;
//using Microsoft.AspNetCore.Http.HttpResults;

//namespace CallExternalApi.Clients.SurveyBasket;

//public class SurveyBasketClient(IHttpClientFactory httpClientFactory) : ISurveyBasketClient
//{
  
//    public async Task<IEnumerable<ResponsePoll>> GetPolls()
//    {
//        var httpClient =  httpClientFactory.CreateClient(SurveyBasketSetting.SurveyBasket);

//        var polls = await httpClient.GetFromJsonAsync<IEnumerable<ResponsePoll>>("/api/polls");

//        return polls ?? [];
//    }
//    public async Task<ResponsePoll> GetPollById(int id)
//    {
//        var httpClient = httpClientFactory.CreateClient(SurveyBasketSetting.SurveyBasket);
//        var poll = await httpClient.GetFromJsonAsync<ResponsePoll>($"api/polls/{id}");
//       //TODO 
//     //  Results Pattern IF Poll Return Is Null

//        return poll!;
//    }

//}
