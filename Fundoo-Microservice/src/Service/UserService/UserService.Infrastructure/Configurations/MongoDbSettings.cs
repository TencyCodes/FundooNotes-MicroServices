namespace UserService.Infrastructure.Configurations;
// This class maps appsettings.json values → strongly typed object
public class MongoDbSettings
{
    public string? ConnectionString { get; set; }
    public string? DatabaseName { get; set; }

    public string UsersCollectionName { get; set; } = "Users";
}
