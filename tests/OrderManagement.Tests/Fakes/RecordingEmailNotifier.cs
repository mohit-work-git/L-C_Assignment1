using OrderManagement.Infrastructure;

namespace OrderManagement.Tests.Fakes;

internal sealed class RecordingEmailNotifier : IEmailNotifier
{
    public List<string?> SentEmails { get; } = [];

    public void SendConfirmation(string? email)
    {
        SentEmails.Add(email);
    }
}
