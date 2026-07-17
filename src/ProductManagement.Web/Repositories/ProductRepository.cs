using Dapper;
using ProductManagement.Web.Data;
using ProductManagement.Web.Models;

namespace ProductManagement.Web.Repositories;

public class ProductRepository(ISqlConnectionFactory connectionFactory) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetPagedAsync(string? search, string sort, int page, int pageSize)
    {
        using var connection = connectionFactory.CreateConnection();
        var whereClause = BuildWhereClause(search);
        var orderBy = sort switch
        {
            "price_asc" => "Price ASC, CreatedAt DESC",
            "price_desc" => "Price DESC, CreatedAt DESC",
            "name_asc" => "Name ASC",
            _ => "CreatedAt DESC"
        };

        var sql = $"""
            SELECT Uuid, Name, Price, Description, CreatedAt
            FROM Products
            {whereClause}
            ORDER BY {orderBy}
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        var products = await connection.QueryAsync<Product>(sql, new
        {
            Search = ToSearchTerm(search),
            Offset = (page - 1) * pageSize,
            PageSize = pageSize
        });

        return products.ToList();
    }

    public async Task<int> CountAsync(string? search)
    {
        using var connection = connectionFactory.CreateConnection();
        var sql = $"""
            SELECT COUNT(1)
            FROM Products
            {BuildWhereClause(search)};
            """;

        return await connection.ExecuteScalarAsync<int>(sql, new { Search = ToSearchTerm(search) });
    }

    public async Task<Product?> GetByUuidAsync(Guid uuid)
    {
        using var connection = connectionFactory.CreateConnection();
        const string sql = """
            SELECT Uuid, Name, Price, Description, CreatedAt
            FROM Products
            WHERE Uuid = @Uuid;
            """;

        return await connection.QuerySingleOrDefaultAsync<Product>(sql, new { Uuid = uuid });
    }

    public async Task CreateAsync(Product product)
    {
        using var connection = connectionFactory.CreateConnection();
        const string sql = """
            INSERT INTO Products (Uuid, Name, Price, Description, CreatedAt)
            VALUES (@Uuid, @Name, @Price, @Description, @CreatedAt);
            """;

        await connection.ExecuteAsync(sql, product);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        using var connection = connectionFactory.CreateConnection();
        const string sql = """
            UPDATE Products
            SET Name = @Name,
                Price = @Price,
                Description = @Description
            WHERE Uuid = @Uuid;
            """;

        return await connection.ExecuteAsync(sql, product) > 0;
    }

    public async Task<bool> DeleteAsync(Guid uuid)
    {
        using var connection = connectionFactory.CreateConnection();
        const string sql = "DELETE FROM Products WHERE Uuid = @Uuid;";

        return await connection.ExecuteAsync(sql, new { Uuid = uuid }) > 0;
    }

    private static string BuildWhereClause(string? search)
    {
        return string.IsNullOrWhiteSpace(search)
            ? string.Empty
            : "WHERE Name LIKE @Search OR Description LIKE @Search";
    }

    private static string? ToSearchTerm(string? search)
    {
        return string.IsNullOrWhiteSpace(search) ? null : $"%{search.Trim()}%";
    }
}
