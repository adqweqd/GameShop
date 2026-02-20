using GameShop.Messages.SharedContracts.Messages;
using System.Reflection;
using GameShop.Messages.SharedContracts.Attributes;

namespace GameShop.Messages.Bll.Helper;

public static class TopicHelper
{
    public static string GetTopicName<T>(T message) where T : BaseMessage
    {
        var type = message.GetType();

        var attr = type.GetCustomAttribute<MessageTopicAttribute>();
        if (attr == null)
        {
            throw new InvalidOperationException($"Тип {type.FullName} не помечен атрибутом {nameof(MessageTopicAttribute)}");
        }
        
        return attr.Name;
    }
}