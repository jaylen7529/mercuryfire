using ChengLin_BackendTest_MidLevel.Models;
using Dapper;

public class MyOfficeRepository
{
    private readonly DapperContext _context;

    public MyOfficeRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MyOfficeAcpd>> GetAll()
    {
        var sql = "SELECT * FROM Myoffice_ACPD";
        using var conn = _context.CreateConnection();
        return await conn.QueryAsync<MyOfficeAcpd>(sql);
    }

    public async Task<MyOfficeAcpd?> GetById(string id)
    {
        var sql = "SELECT * FROM Myoffice_ACPD WHERE Id=@Id";
        using var conn = _context.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<MyOfficeAcpd>(sql, new { id });
    }

    public async Task<string> Create(CreateMyOfficeDto dto)
    {
        using var conn = _context.CreateConnection();

        var id = await conn.QuerySingleAsync<string>("sp_GenerateId",
            commandType: System.Data.CommandType.StoredProcedure);

        var sql = @"INSERT INTO Myoffice_ACPD
                    VALUES (@Id,@Name,@Department,@Status,GETDATE())";

        await conn.ExecuteAsync(sql, new
        {
            Id = id,
            dto.Name,
            dto.Department,
            dto.Status
        });

        return id;
    }

    public async Task<int> Update(string id, UpdateMyOfficeDto dto)
    {
        var sql = @"UPDATE Myoffice_ACPD
                    SET Name=@Name,
                        Department=@Department,
                        Status=@Status
                    WHERE Id=@Id";

        using var conn = _context.CreateConnection();

        return await conn.ExecuteAsync(sql, new
        {
            Id = id,
            dto.Name,
            dto.Department,
            dto.Status
        });
    }

    public async Task<int> Delete(string id)
    {
        var sql = "DELETE FROM Myoffice_ACPD WHERE Id=@Id";

        using var conn = _context.CreateConnection();

        return await conn.ExecuteAsync(sql, new { id });
    }
}