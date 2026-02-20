using Centrifugo.AspNetCore.Abstractions;
using Centrifugo.AspNetCore.Extensions;
using Centrifugo.AspNetCore.Models.Request;
using GameShop.Messages.Bll.Helper;
using GameShop.Messages.Bll.Interfaces;
using GameShop.Messages.SharedContracts.Messages;

namespace GameShop.Messages.Centrifugo.Implementations;

public class CentrifugoMessageService : IMessageService
{
    private readonly ICentrifugoClient _client;
    
    public CentrifugoMessageService(ICentrifugoClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    public async Task Publish<T>(T message) where T : BaseMessage
    {
        var topicName = TopicHelper.GetTopicName(message);

        await _client.Publish(
            new PublishParams
            {
                Channel = topicName, Data = message
            });
    }
}