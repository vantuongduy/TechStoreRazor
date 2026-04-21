using Oracle.ManagedDataAccess.Client;
using TechStoreRazor.Models;

namespace TechStoreRazor.Data;

public class CategoryRepository
{
    private readonly OracleDb _db;

    public CategoryRepository(OracleDb db)
    {
        _db = db;
    }

    public List<DanhMuc> GetAll()
    {
        var list = new List<DanhMuc>();
        using var conn = _db.GetConnection();
        conn.Open();

        using var cmd = new OracleCommand("SELECT MaDanhMuc, TenDanhMuc FROM DANHMUC ORDER BY TenDanhMuc", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new DanhMuc
            {
                MaDanhMuc = reader.GetDecimal(0),
                TenDanhMuc = reader.GetString(1)
            });
        }

        return list;
    }
}