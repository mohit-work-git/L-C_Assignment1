namespace OrderManagement.Infrastructure;

public interface IEmailNotifier
{
    void SendConfirmation(string? email);
}
