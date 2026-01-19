namespace foras_core_application.Services.Interfaces.Infrastructure;

public interface IServiceBusService
{
    Task SendAsync<TMessageType>(TMessageType message, string queueOrTopicName, DateTime? scheduledSendDateTime = null, Dictionary<string, object>? properties = null);
}