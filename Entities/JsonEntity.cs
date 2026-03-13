using System.Text.Json;
using System.Text.Json.Serialization;

namespace JsonGen.Entities;

using JsonEntry = Dictionary<string, object?>;

public class FieldDefinition(string name, string value)
{
    public string Name {get; set;} = name;
    public string Value { get; set; } = value;
}

public class JsonEntity
{
    public JsonEntity () {}

    private List<FieldDefinition> Fields = [];
    private JsonEntry Entry = [];

    public void GenerateTemplate(string outputPath, int count)
    {
        List<JsonEntry> jsonTemplate = [];

        for(int i = 0; i < count; ++i)
            jsonTemplate.Add(
                GenerateEntry()
            );

        var json = JsonSerializer.Serialize(jsonTemplate, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        
        string extension = Path.GetExtension(outputPath);
        if (string.IsNullOrEmpty(extension))
        {
            // não tem extensão, é só uma pasta
            outputPath = Path.Combine(outputPath, "output.json");
        }

        File.WriteAllText(outputPath, json);
    }

    private JsonEntry GenerateEntry()
    {
        JsonEntry entry = [];
        foreach(var field in Fields)
        {
            entry[field.Name] = field.Value switch
            {
                "guid" => Guid.NewGuid(),
                "string" => "",
                "int" or "number" => 0,
                "double" => 0.0,
                "bool" => false,
                "null" => null,
                _ => throw new ArgumentException($"Tipo {field.Value} inválido")
            };
        }

        return entry;
    }

    public void AddNewField(string especifications)
    {
        string[] fieldProperties = especifications.Split(";");

        Fields.Add(new FieldDefinition(
            fieldProperties[0].Trim(), 
            fieldProperties[1].ToLower().Trim()
        ));
    }
}
