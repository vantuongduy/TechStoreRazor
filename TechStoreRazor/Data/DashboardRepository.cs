using Oracle.ManagedDataAccess.Client;
using System.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Data;

public class DashboardRepository
{
    private readonly OracleDb _db;

    public DashboardRepository(OracleDb db)
    {
        _db = db;
    }

    public DashboardStats GetStats()
    {
        var stats = new DashboardStats();

        using var conn = _db.GetConnection();
        conn.Open();

        using (var cmd = new OracleCommand("BEGIN :result := FN_TONG_DOANHTHU; END;", conn))
        {
            var output = new OracleParameter("result", OracleDbType.Decimal)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(output);
            cmd.ExecuteNonQuery();
            stats.TongDoanhThu = Convert.ToDecimal(output.Value.ToString());
        }

        using (var cmd = new OracleCommand("SELECT COUNT(*) FROM SANPHAM", conn))
        {
            stats.TongSanPham = Convert.ToInt32(cmd.ExecuteScalar());
        }

        using (var cmd = new OracleCommand("SELECT COUNT(*) FROM DONHANG", conn))
        {
            stats.TongDonHang = Convert.ToInt32(cmd.ExecuteScalar());
        }

        using (var cmd = new OracleCommand("SELECT COUNT(*) FROM KHACHHANG", conn))
        {
            stats.TongKhachHang = Convert.ToInt32(cmd.ExecuteScalar());
        }

        return stats;
    }
}