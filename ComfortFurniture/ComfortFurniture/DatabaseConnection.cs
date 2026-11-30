namespace ComfortFurniture;

internal static class DatabaseConnection
{
    // Имя сервера указано по подключению из SSMS: localhost.
    // Если в SSMS используется другой сервер, измените значение после Server=.
    internal const string ConnectionString =
        "Server=localhost;Database=ComfortFurniture;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
}
