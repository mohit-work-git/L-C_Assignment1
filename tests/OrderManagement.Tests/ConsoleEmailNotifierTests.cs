using OrderManagement.Domain;
using OrderManagement.Infrastructure;

namespace OrderManagement.Tests;

public sealed class ConsoleEmailNotifierTests
{
    [Fact]
    public void Writes_the_original_confirmation_messages()
    {
        var writer = new StringWriter();
        var notifier = new ConsoleEmailNotifier(writer);

        notifier.SendConfirmation("rahul@example.com");

        var expected =
            OrderMessages.SendingConfirmationEmail("rahul@example.com") + Environment.NewLine +
            OrderMessages.EmailSent + Environment.NewLine;
        Assert.Equal(expected, writer.ToString());
    }
}
