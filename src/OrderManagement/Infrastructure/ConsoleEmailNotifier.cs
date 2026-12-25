using OrderManagement.Domain;

namespace OrderManagement.Infrastructure;

public sealed class ConsoleEmailNotifier : IEmailNotifier
{
    private readonly TextWriter output;

    public ConsoleEmailNotifier(TextWriter output)
    {
        this.output = output;
    }

    public void SendConfirmation(string? email)
    {
        output.WriteLine(OrderMessages.SendingConfirmationEmail(email));
        output.WriteLine(OrderMessages.EmailSent);
    }
}
