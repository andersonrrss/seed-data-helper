using System.CommandLine;
using JsonGen.Commands;

class Program
{
    static int Main(string[] args)
    {
        /// Comandos CLI única (vai ser assim e foda-se)
        /// jsongen <nome do arquivo> <quantidade de repetições>
        /// -f ou --field -> criam um campo
        /// -f <nome do campo> <tipo do campo> <valor padrão ou auto/--auto>
        /// -o ou --output o caminho de saída do JSON
        
        var rootCommand = RootCommandBuilder.Build();
        ParseResult parseResult = rootCommand.Parse(args);
        return parseResult.Invoke();
    }
}