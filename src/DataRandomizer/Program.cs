using DataRandomizer;
using DataRandomizer.Cli;

var app = new ConsoleApp(new RandomDataService());
return app.Run(args, Console.Out, Console.Error);
