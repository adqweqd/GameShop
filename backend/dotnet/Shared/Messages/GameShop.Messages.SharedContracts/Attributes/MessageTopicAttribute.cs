namespace GameShop.Messages.SharedContracts.Attributes;


[AttributeUsage(AttributeTargets.Class)]
public class MessageTopicAttribute : Attribute
{
    public string Name { get; }

    public MessageTopicAttribute(string name)
    {
        Name = name;
    }
}