using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using System.Net;
using Microsoft.Extensions.Http.Resilience;

namespace Retry_CircuitBreaker_Using_Polly.Resilience
{
    public static class OrderPipeline
    {
        public static void Configure(ResiliencePipelineBuilder<HttpResponseMessage> builder)
        {
            //builder.AddRetry(new RetryStrategyOptions<HttpResponseMessage>
            builder.AddCircuitBreaker(new CircuitBreakerStrategyOptions<HttpResponseMessage>
            {
                FailureRatio = 1.0,                  // يجب أن تفشل كل الطلبات
                MinimumThroughput = 2,               // بعد طلبين فقط
                SamplingDuration = TimeSpan.FromMinutes(1),
                BreakDuration = TimeSpan.FromMinutes(1),

                ShouldHandle = args =>
                {
                    return ValueTask.FromResult(
                        args.Outcome.Result is not null &&
                        (
                            args.Outcome.Result.StatusCode == HttpStatusCode.RequestTimeout ||
                            args.Outcome.Result.StatusCode == HttpStatusCode.TooManyRequests ||
                            (int)args.Outcome.Result.StatusCode >= 500
                        ));
                },

                OnOpened = args =>
                {
                    Console.WriteLine("🔴 Circuit Opened");

                    return ValueTask.CompletedTask;
                },

                OnHalfOpened = args =>
                {
                    Console.WriteLine("🟡 Circuit Half Open");

                    return ValueTask.CompletedTask;
                },

                OnClosed = args =>
                {
                    Console.WriteLine("🟢 Circuit Closed");

                    return ValueTask.CompletedTask;
                }
            })
                .AddRetry(new HttpRetryStrategyOptions
                {

                    MaxRetryAttempts = 4,

                    //// if i use HttpRetryStrategyOptions , u can use ShouldHandle to handle the exception or the response status code, but if i use RetryStrategyOptions<HttpResponseMessage> , u can only handle the response status code, not the exception

                    //ShouldHandle = args =>
                    //{
                    //    if (args.Outcome.Exception is HttpRequestException)
                    //        return ValueTask.FromResult(true);

                    //    var response = args.Outcome.Result;

                    //    return ValueTask.FromResult(
                    //        response != null &&
                    //        (
                    //            response.StatusCode == HttpStatusCode.TooManyRequests ||
                    //            (int)response.StatusCode >= 500
                    //        ));
                    //},

                    DelayGenerator = args =>
                    {
                        Console.WriteLine($"Attempt {args.AttemptNumber + 1} - Retrying due to error.");

                        return ValueTask.FromResult<TimeSpan?>(
                            TimeSpan.FromSeconds(5 + args.AttemptNumber + 1));
                    },

                    OnRetry = args =>
                    {
                        Console.ForegroundColor = ConsoleColor.Red;

                        Console.WriteLine($"Retry #{args.AttemptNumber + 1}");

                        Console.ResetColor();

                        return ValueTask.CompletedTask;
                    }
                });

        }
    }
}
