namespace Shared.Configurations;

public class ElasticSettings
{
    public const string SectionName = "Elastic";

    public string Url { get; set; }

    public string Username { get; set; } = "elastic";

    public string Password { get; set; } = string.Empty;
}
