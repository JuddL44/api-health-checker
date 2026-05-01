using System.CommandLine;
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