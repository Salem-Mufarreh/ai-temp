using foras_core_application.Services.Interfaces.Infrastructure;
using foras_core_common;
using foras_core_infrastructure.Models;

namespace foras_core_infrastructure.Events.MessageServices;

public class BaseServiceBusMessageService
{
    protected readonly IServiceBusService ServiceBusService;
    protected readonly IUserContext UserContext;

    protected BaseServiceBusMessageService(IServiceBusService serviceBusService, IUserContext userContext)
    {
        ServiceBusService = serviceBusService;
        UserContext = userContext;
    }

    protected Task SendAsync<TDto>(TDto data, EventMetadata metadata, string queueOrTopicName)
    {

        var context = new EventContext(
            UserContext.UserId,
            UserContext.TenantId,
            UserContext.CorrelationId,
            UserContext.IpAddress ?? string.Empty);

        var message = new EventMessage<TDto>(context, metadata, data);

        return ServiceBusService.SendAsync(message, queueOrTopicName);
    }
}