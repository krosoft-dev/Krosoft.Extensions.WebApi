namespace Krosoft.Extensions.WebApi.Models;

public record WebApiSettings
{
    public string[] AllowedOrigins { get; set; } = [];
    public string[] ExposedHeaders { get; set; } = [];
    public string[] Cultures { get; set; } = [];

    /// <summary>
    /// Réservé aux API internes : expose le message de l'exception racine (tables, contraintes...).
    /// </summary>
    public bool IncludeInnerExceptionDetails { get; set; }
}