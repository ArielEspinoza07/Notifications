namespace ArielEspinoza.Notifications.Abstractions;

public interface IMailNotifiable : INotifiable
{
    IEmail Email { get; }
}