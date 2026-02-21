using CallExternalApi.Clients.FileStore;
using CallExternalApi.Clients.SurveyBasket;
using CallExternalApi.Handler;
using CallExternalApi.Setting;
using Refit;

namespace CallExternalApi;

public static class DependanceInjection
{
    public static IServiceCollection AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddOpenApis()
              .AddHttpClient(configuration)
              .AddRefit(configuration);
        //Use Memory Cache 
        services.AddMemoryCache();

        //  services.AddScoped<ISurveyBasketClient, SurveyBasketClient>();

          services.AddScoped<IAuthTokenService, AuthTokenService>();
          services.AddScoped<AuthHeaderHandler>();

        return services;
    }
    public static IServiceCollection AddOpenApis(this IServiceCollection services)
    {

        // Add services to the container.

        services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        services.AddOpenApi();

        return services;
    }
    public static IServiceCollection AddHttpClient(this IServiceCollection services, IConfiguration configuration)
    {
        //services.AddOptions<SurveyBasketSetting>()
        //    .BindConfiguration(nameof(SurveyBasketSetting))
        //    .ValidateDataAnnotations()
        //    .ValidateOnStart();

        //var surveyBasket = configuration.GetSection(SurveyBasketSetting.SurveyBasket).Get<SurveyBasketSetting>();

        //services.AddHttpClient(SurveyBasketSetting.SurveyBasket, client =>
        //{
        //    client.BaseAddress = new Uri(surveyBasket!.BaseAddress);
        //    client.DefaultRequestHeaders.Add(SurveyBasketSetting.Accpet, surveyBasket.Accept);
        //});
        return services;
    }
    public static IServiceCollection AddRefit(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SurveyBasketSetting>()
    .BindConfiguration(SurveyBasketSetting.SurveyBasket)
    .ValidateDataAnnotations()
    .ValidateOnStart();

        var surveyBasket = configuration.GetSection(SurveyBasketSetting.SurveyBasket).Get<SurveyBasketSetting>();
  
        services
    .AddRefitClient<ISurveyBasketClient>()
    .ConfigureHttpClient(c =>
    {
        c.BaseAddress = new Uri(surveyBasket!.BaseAddress);
        c.DefaultRequestHeaders.Add("x-api-key",surveyBasket.XApikey);
        
        }).
        AddHttpMessageHandler<AuthHeaderHandler>();

        // Add IFileStore

        services.AddOptions<FileStoreSetting>()
.BindConfiguration(FileStoreSetting.FileStore)
.ValidateDataAnnotations()
.ValidateOnStart();

        var fileStore = configuration.GetSection(FileStoreSetting.FileStore).Get<FileStoreSetting>();
        services
    .AddRefitClient<IFileStoreClient>()
    .ConfigureHttpClient(c =>
    {
        c.BaseAddress = new Uri(fileStore!.BaseAddress);


    });

             return services;
    } 
}
