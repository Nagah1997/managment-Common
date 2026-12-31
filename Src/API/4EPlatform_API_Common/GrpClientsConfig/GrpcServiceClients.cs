using Grpc.Core;
using Grpc.Net.Client.Configuration;

namespace _4EPlatform_Common_API.GrpClientsConfig
{
    public static class GrpcServiceClients
    {
        public static IHttpClientBuilder AddGrpcServiceClient<TService>(
     this IServiceCollection services,
     string serviceUrl)
     where TService : ClientBase
        {
            return services.AddGrpcClient<TService>(o =>
            {
                o.Address = new Uri(serviceUrl);

                // ============ Retry Policy على الـ Unavailable errors ============
                o.ChannelOptionsActions.Add(channelOptions =>
                {
                    channelOptions.ServiceConfig = new ServiceConfig
                    {
                        MethodConfigs =
                        {
                            new MethodConfig
                            {
                                Names = { MethodName.Default },
                                RetryPolicy = new RetryPolicy
                                {
                                    MaxAttempts = 5,
                                    InitialBackoff = TimeSpan.FromMilliseconds(100),
                                    MaxBackoff = TimeSpan.FromSeconds(1),
                                    BackoffMultiplier = 2,
                                    RetryableStatusCodes = { StatusCode.Unavailable }
                                }
                            }
                        }
                    };
                });

                o.CallOptionsActions.Add(async (callOptionsContext) =>
                {
                    var tokenService = callOptionsContext.ServiceProvider.GetRequiredService<ITokenService>();
                    var callOptions = tokenService.AcquireToken().Result;
                    callOptionsContext.CallOptions = callOptions;
                });
            })
            // ============ Keep-Alive + Idle Timeout على الـ Handler ============
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1), // لازم يكون أقل من idle timeout بتاع الـ LB/Ingress قدامك
                KeepAlivePingDelay = TimeSpan.FromSeconds(30),
                KeepAlivePingTimeout = TimeSpan.FromSeconds(10),
                EnableMultipleHttp2Connections = true
            });
        }
    }
}