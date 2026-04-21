using Oracle.ManagedDataAccess.Client;
using TechStoreRazor.Models;

namespace TechStoreRazor.Data;

public class CustomerRepository
{
    private readonly OracleDb _db;

    public CustomerRepository(OracleDb db)
    {
        _db = db;
    }

    public List<KhachHang> GetAll()
    {
        var list = new List<KhachHang>();
        using var conn = _db.GetConnection();
        conn.Open();

        using var cmd = new OracleCommand("SELECT MaKH, TenKH, SDT, Email, DiaChi FROM KHACHHANG ORDER BY MaKH DESC", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new KhachHang
            {
                MaKH = reader.GetDecimal(0),
                TenKH = reader.GetString(1),
                SDT = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Email = reader.IsDBNull(3) ? "" : reader.GetString(3),
                DiaChi = reader.IsDBNull(4) ? "" : reader.GetString(4)
            });
        }

        return list;
    }
}