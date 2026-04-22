namespace LabelService.Infrastructure.Configurations;

// Strongly typed config → binds appsettings.json
// Keeps infra flexible across environments (dev/staging/prod)
public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;

    public string LabelsCollection { get; set; } = "Labels";
    public string MappingCollection { get; set; } = "NoteLabelMappings";
}