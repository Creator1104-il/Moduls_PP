using Microsoft.Data.SqlClient;
using System.Data;

namespace ComfortFurniture.Services;

public sealed class RawMaterialCalculator
{
    private readonly string _connectionString;

    public RawMaterialCalculator(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Строка подключения к базе данных не задана.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public int CalculateRequiredMaterial(
        int productTypeId,
        int materialTypeId,
        int productQuantity,
        double parameterOne,
        double parameterTwo)
    {
        if (productTypeId <= 0 || materialTypeId <= 0 || productQuantity <= 0 ||
            !double.IsFinite(parameterOne) || !double.IsFinite(parameterTwo) ||
            parameterOne <= 0 || parameterTwo <= 0)
        {
            return -1;
        }

        const string query = """
            SELECT pt.Coefficient, mt.LossRate
            FROM dbo.ProductTypes AS pt
            CROSS JOIN dbo.MaterialTypes AS mt
            WHERE pt.ProductTypeId = @ProductTypeId
              AND mt.MaterialTypeId = @MaterialTypeId;
            """;

        try
        {
            decimal firstParameter = Convert.ToDecimal(parameterOne);
            decimal secondParameter = Convert.ToDecimal(parameterTwo);

            if (firstParameter <= 0 || secondParameter <= 0)
            {
                return -1;
            }

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand(query, connection);
            command.Parameters.Add("@ProductTypeId", SqlDbType.Int).Value = productTypeId;
            command.Parameters.Add("@MaterialTypeId", SqlDbType.Int).Value = materialTypeId;

            using SqlDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return -1;
            }

            decimal productCoefficient = reader.GetDecimal(0);
            decimal materialLossRate = reader.GetDecimal(1);

            if (productCoefficient <= 0 || materialLossRate < 0 || materialLossRate >= 1)
            {
                return -1;
            }

            decimal baseMaterial = firstParameter * secondParameter *
                                   productCoefficient * productQuantity;
            if (baseMaterial <= 0)
            {
                return -1;
            }

            // В таблице MaterialTypes процент потерь хранится долей: 0,008 означает 0,8 %.
            decimal materialWithLosses = baseMaterial * (1 + materialLossRate);
            decimal roundedMaterial = decimal.Ceiling(materialWithLosses);

            if (roundedMaterial > int.MaxValue)
            {
                return -1;
            }

            return (int)roundedMaterial;
        }
        catch (Exception exception) when (
            exception is SqlException or OverflowException or InvalidCastException or FormatException or ArgumentException or InvalidOperationException)
        {
            return -1;
        }
    }
}
