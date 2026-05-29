using MediatR;
using Microsoft.Extensions.Logging;
using System.Transactions;

namespace SaaS3.BuildingBlocks.Application.Behaviors;

public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<TransactionBehavior<TRequest, TResponse>> _logger;

    public TransactionBehavior(ILogger<TransactionBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (IsNotCommand())
            return await next();

        var requestName = typeof(TRequest).Name;

        try
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            var response = await next();
            scope.Complete();
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Transaction failed for {RequestName}", requestName);
            throw;
        }
    }

    private static bool IsNotCommand()
    {
        var type = typeof(TRequest);
        return !type.Name.EndsWith("Command") && !type.Name.EndsWith("Command`1");
    }
}
