using ComfortFurniture.Models;
using ComfortFurniture.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ComfortFurniture.Data;

internal sealed class ProductRepository
{
    public async Task<List<ProductListItem>> GetProductsAsync()
    {
        const string productsQuery = """
            SELECT
                p.ProductId,
                p.Article,
                pt.ProductTypeName,
                p.ProductName,
                p.MinPartnerPrice,
                mt.MaterialTypeName AS MainMaterial
            FROM dbo.Products AS p
            INNER JOIN dbo.ProductTypes AS pt
                ON pt.ProductTypeId = p.ProductTypeId
            INNER JOIN dbo.MaterialTypes AS mt
                ON mt.MaterialTypeId = p.MainMaterialTypeId
            ORDER BY pt.ProductTypeName, p.ProductName;
            """;

        const string workshopTimesQuery = """
            SELECT ProductId, ProductionTimeHours
            FROM dbo.ProductWorkshops;
            """;

        var products = new List<ProductListItem>();
        var workshopTimes = new Dictionary<int, List<decimal>>();

        await using var connection = new SqlConnection(DatabaseConnection.ConnectionString);
        await connection.OpenAsync();

        await using (var command = new SqlCommand(productsQuery, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                products.Add(new ProductListItem
                {
                    ProductId = reader.GetInt32(0),
                    Article = reader.GetString(1),
                    ProductTypeName = reader.GetString(2),
                    ProductName = reader.GetString(3),
                    MinPartnerPrice = reader.GetDecimal(4),
                    MainMaterial = reader.GetString(5)
                });
            }
        }

        await using (var command = new SqlCommand(workshopTimesQuery, connection))
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                int productId = reader.GetInt32(0);
                decimal productionTime = reader.GetDecimal(1);

                if (!workshopTimes.TryGetValue(productId, out List<decimal>? times))
                {
                    times = new List<decimal>();
                    workshopTimes.Add(productId, times);
                }

                times.Add(productionTime);
            }
        }

        foreach (ProductListItem product in products)
        {
            workshopTimes.TryGetValue(product.ProductId, out List<decimal>? times);
            product.ProductionTimeHours = ProductionTimeCalculator.CalculateTotalHours(
                times ?? new List<decimal>());
        }

        return products;
    }

    public async Task<List<ProductWorkshopListItem>> GetProductWorkshopsAsync(int productId)
    {
        const string query = """
            SELECT
                w.WorkshopName,
                w.WorkersCount,
                pw.ProductionTimeHours
            FROM dbo.ProductWorkshops AS pw
            INNER JOIN dbo.Workshops AS w
                ON w.WorkshopId = pw.WorkshopId
            WHERE pw.ProductId = @ProductId
            ORDER BY w.WorkshopId;
            """;

        var items = new List<ProductWorkshopListItem>();

        await using var connection = new SqlConnection(DatabaseConnection.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            items.Add(new ProductWorkshopListItem
            {
                WorkshopName = reader.GetString(0),
                WorkersCount = reader.GetInt32(1),
                ProductionTimeHours = reader.GetDecimal(2)
            });
        }

        return items;
    }

    public async Task<List<LookupItem>> GetProductTypesAsync()
    {
        const string query = """
            SELECT ProductTypeId, ProductTypeName
            FROM dbo.ProductTypes
            ORDER BY ProductTypeName;
            """;

        var items = new List<LookupItem>();

        await using var connection = new SqlConnection(DatabaseConnection.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            items.Add(new LookupItem
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return items;
    }

    public async Task<List<LookupItem>> GetMaterialTypesAsync()
    {
        const string query = """
            SELECT MaterialTypeId, MaterialTypeName
            FROM dbo.MaterialTypes
            ORDER BY MaterialTypeName;
            """;

        var items = new List<LookupItem>();

        await using var connection = new SqlConnection(DatabaseConnection.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            items.Add(new LookupItem
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return items;
    }

    public async Task<ProductEditModel?> GetProductForEditAsync(int productId)
    {
        const string query = """
            SELECT
                ProductId,
                Article,
                ProductTypeId,
                ProductName,
                MinPartnerPrice,
                MainMaterialTypeId
            FROM dbo.Products
            WHERE ProductId = @ProductId;
            """;

        await using var connection = new SqlConnection(DatabaseConnection.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new ProductEditModel
        {
            ProductId = reader.GetInt32(0),
            Article = reader.GetString(1),
            ProductTypeId = reader.GetInt32(2),
            ProductName = reader.GetString(3),
            MinPartnerPrice = reader.GetDecimal(4),
            MainMaterialTypeId = reader.GetInt32(5)
        };
    }

    public async Task InsertProductAsync(ProductEditModel product)
    {
        const string query = """
            INSERT INTO dbo.Products
                (Article, ProductTypeId, ProductName, MinPartnerPrice, MainMaterialTypeId)
            VALUES
                (@Article, @ProductTypeId, @ProductName, @MinPartnerPrice, @MainMaterialTypeId);
            """;

        await using var connection = new SqlConnection(DatabaseConnection.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        AddProductParameters(command, product);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateProductAsync(ProductEditModel product)
    {
        const string query = """
            UPDATE dbo.Products
            SET
                Article = @Article,
                ProductTypeId = @ProductTypeId,
                ProductName = @ProductName,
                MinPartnerPrice = @MinPartnerPrice,
                MainMaterialTypeId = @MainMaterialTypeId
            WHERE ProductId = @ProductId;
            """;

        await using var connection = new SqlConnection(DatabaseConnection.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        AddProductParameters(command, product);
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = product.ProductId;

        int affectedRows = await command.ExecuteNonQueryAsync();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException(
                "Запись продукции не найдена. Обновите список и повторите попытку.");
        }
    }

    private static void AddProductParameters(SqlCommand command, ProductEditModel product)
    {
        command.Parameters.Add("@Article", SqlDbType.NVarChar, 50).Value = product.Article;
        command.Parameters.Add("@ProductTypeId", SqlDbType.Int).Value = product.ProductTypeId;
        command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 200).Value = product.ProductName;

        SqlParameter priceParameter = command.Parameters.Add("@MinPartnerPrice", SqlDbType.Decimal);
        priceParameter.Precision = 18;
        priceParameter.Scale = 2;
        priceParameter.Value = product.MinPartnerPrice;

        command.Parameters.Add("@MainMaterialTypeId", SqlDbType.Int).Value = product.MainMaterialTypeId;
    }
}
