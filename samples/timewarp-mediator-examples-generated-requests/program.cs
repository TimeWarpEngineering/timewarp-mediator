#region Purpose
// Sends Actions a sibling generator emits; Mediator dispatches them through the declared pattern.
#endregion

using TimeWarp.Mediator.Examples.GeneratedRequests;

internal static class Program
{
  private static async Task<int> Main()
  {
    ServiceCollection serviceCollection = new();
    serviceCollection.AddGeneratedMediator();
    await using ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();
    using IServiceScope serviceScope = serviceProvider.CreateScope();
    ISender sender = serviceScope.ServiceProvider.GetRequiredService<ISender>();

    Greet.Response greetingResponse = await sender.Send(new CalculatorState.GreetActionSet.Action(new Greet("Ada")));
    Add.Response sumResponse = await sender.Send(new CalculatorState.AddActionSet.Action(new Add(2, 3)));

    string traced = string.Join(",", TraceBehavior<CalculatorState.GreetActionSet.Action, Greet.Response>.Seen)
        + "," + string.Join(",", TraceBehavior<CalculatorState.AddActionSet.Action, Add.Response>.Seen);
    if (greetingResponse.Text != "Hello, Ada" || sumResponse.Sum != 5 || traced != "GreetActionSet,AddActionSet")
    {
      Console.Error.WriteLine("unexpected: " + greetingResponse.Text + " " + sumResponse.Sum + " " + traced);
      return 1;
    }

    Console.WriteLine("greet:" + greetingResponse.Text);
    Console.WriteLine("add:" + sumResponse.Sum);
    return 0;
  }
}
