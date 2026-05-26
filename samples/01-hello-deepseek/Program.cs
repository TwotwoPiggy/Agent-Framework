using AgentBox;

Console.WriteLine("Hello, AgentBox!");

// 1. One line to create an agent from appsettings.json
var agent = AgentFactory.Create("You are a helpful AI assistant. Please respond clearly and concisely in Chinese.", name: "DeepSeekAgent");

Console.WriteLine($"\nAgent [{agent.Name}] is ready!");
Console.WriteLine("Type 'exit' to quit.\n");

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.ToLower() == "exit")
    {
        break;
    }

    try
    {
        Console.Write("Agent: ");
        await foreach (var update in agent.RunStreamingAsync(input))
        {
            Console.Write(update.Text);
        }
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[Error]: {ex.Message}");
    }
}
