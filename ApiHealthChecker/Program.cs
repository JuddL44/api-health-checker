using System.CommandLine;
using System.CommandLine.Invocation;
using System.Diagnostics;

var urlsArgument = new Argument<string[]>(
    "urls",
    "One or more API endpoints to check"
    )
{ Arity = ArgumentArity.OneOrMore };
var timeoutOption = new Option<int>(
    "--timeout",
    getDefaultValue: () => 5,
    "Request timeout in seconds"
    );
var verboseOption = new Option<bool>(
    "--verbose",
    "Show detailed response info"
    );
var rootCommand = new RootCommand(
    "API Health Checker | Ping REST endpoints and report status, latency, and health"
    );

rootCommand.Add(urlsArgument);
rootCommand.Add(timeoutOption);
rootCommand.Add(verboseOption);

rootCommand.SetHandler(async (InvocationContext context) =>
{
    var urls = context.ParseResult.GetValueForArgument(urlsArgument);
    var timeout = context.ParseResult.GetValueForOption(timeoutOption);
    var verbose = context.ParseResult.GetValueForOption(verboseOption);

    Console.WriteLine("\n--- 🦋 API Health Checker by Judd Lasater 🦋 ---");
    using var client = new HttpClient();
    client.Timeout = TimeSpan.FromSeconds(timeout);
    foreach (var url in urls)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var response = await client.GetAsync(url);
            sw.Stop();

            var statusCode = (int)response.StatusCode;
            var latency = sw.ElapsedMilliseconds;
            var emoji = response.IsSuccessStatusCode ? "✅" : "⚠️";

            Console.WriteLine($"\n{emoji} [ {url} ]");
            Console.WriteLine($"Status | {statusCode} {response.ReasonPhrase}");
            Console.WriteLine($"Latency | {latency}ms");

            if (verbose)
            {
                Console.WriteLine($"Headers:");
                foreach (var header in response.Headers.Take(5))
                {
                    Console.WriteLine($"{header.Key} | {string.Join(", ", header.Value)}");
                }
            }
        }
        catch (TaskCanceledException)
        {
            sw.Stop();
            Console.WriteLine($"\n❌  {url}");
            Console.WriteLine($"Status | TIMEOUT after {timeout}s");
        }
        catch (HttpRequestException ex)
        {
            sw.Stop();
            Console.WriteLine($"\n❌  {url}");
            Console.WriteLine($"Status | UNREACHABLE - {ex.Message}");
        }

        Console.WriteLine();
    }
});

await rootCommand.InvokeAsync(args);