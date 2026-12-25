using OrderManagement.Presentation;

namespace OrderManagement.Tests.Fakes;

internal sealed class StringOrderView
{
    public StringOrderView()
    {
        Writer = new StringWriter();
        View = new ConsoleOrderView(Writer);
    }

    public StringWriter Writer { get; }

    public ConsoleOrderView View { get; }

    public string Output => Writer.ToString();
}
