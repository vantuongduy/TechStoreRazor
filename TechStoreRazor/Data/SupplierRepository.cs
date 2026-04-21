using Oracle.ManagedDataAccess.Client;
using TechStoreRazor.Models;

namespace TechStoreRazor.Data;

public class SupplierRepository
{
    private readonly OracleDb _db;

    public SupplierRepository(OracleDb db)
    {
        _db = db;
    }

    public List<NhaCungCap> GetAll()
    {
        var list = new List<NhaCungCap>();
        using var conn = _db.GetConnection();
        conn.Open();

        using var cmd = new OracleCommand("SELECT MaNCC, TenNCC, SDT, DiaChi FROM NHACUNGCAP ORDER BY TenNCC", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new NhaCungCap
            {
                MaNCC = reader.GetDecimal(0),
                TenNCC = reader.GetString(1),
                SDT = reader.IsDBNull(2) ? "" : reader.GetString(2),
                DiaChi = reader.IsDBNull(3) ? "" : reader.GetString(3)
            });
        }

        return list;
    }
}