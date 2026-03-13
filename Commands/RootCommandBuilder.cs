using System.CommandLine;
using JsonGen.Entities;

namespace JsonGen.Commands;

public class RootCommandBuilder
{
    public static RootCommand Build()
    {
        Option<int> countOption = new("--count", "-c")
        {
            Description = "Quantidade de vezes que o objeto será repetido no JSON",
            DefaultValueFactory = parseResult => 10,
        };
        
        Option<string[]> fieldOption = new("--field", "-f")
        {
            Description = "Define um novo campo no JSON a partir do nome do campo e do tipo desejado",
            AllowMultipleArgumentsPerToken = false,
            Arity = ArgumentArity.OneOrMore,
            Required = true,
            HelpName = "nome;tipo"
        };

        Option<string> outputOption = new("--output", "-o")                                                                     
        {                                           
            Description = "O caminho de saída do arquivo .json"
        };                                                                                                                                                                                                                 
        
        RootCommand rootCommand = new("Gerador de estrutuda de JSON");

        rootCommand.Options.Add(fieldOption);
        rootCommand.Options.Add(outputOption);
        rootCommand.Options.Add(countOption);

        countOption.Validators.Add(result =>
        {
            if(result.GetValue(countOption) < 1)
                result.AddError("--count não pode receber um valor menor que 1");
        });
        
        rootCommand.SetAction(parseResult =>
        { 
            var outputPath = parseResult.GetValue(outputOption) ?? "./output.json";

            var count = parseResult.GetValue(countOption);

            var json = new JsonEntity();
            var fields = parseResult.GetValue(fieldOption)!;

            foreach(var field in fields)
                json.AddNewField(field);

            json.GenerateTemplate(outputPath, count);

            return 0;
        });

        return rootCommand;
    }
}
