using GameShop.Messages.SharedContracts.Messages;

namespace GameShop.Messages.Bll.Interfaces;

public interface IMessageService
{
    Task Publish<T>(T message) where T : BaseMessage;
}