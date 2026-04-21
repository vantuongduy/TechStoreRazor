using Oracle.ManagedDataAccess.Client;
using TechStoreRazor.Models;

namespace TechStoreRazor.Data;

public class ReviewRepository
{
    private readonly OracleDb _db;

    public ReviewRepository(OracleDb db)
    {
        _db = db;
    }

    public List<DanhGia> GetAll()
    {
        var list = new List<DanhGia>();
        using var conn = _db.GetConnection();
        conn.Open();

        using var cmd = new OracleCommand("SELECT MaDanhGia, MaSP, SoSao, NoiDung, NgayDanhGia FROM DANHGIA ORDER BY MaDanhGia DESC", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new DanhGia
            {
                MaDanhGia = reader.GetDecimal(0),
                MaSP = reader.GetDecimal(1),
                SoSao = Convert.ToInt32(reader.GetDecimal(2)),
                NoiDung = reader.IsDBNull(3) ? "" : reader.GetString(3),
                NgayDanhGia = reader.GetDateTime(4)
            });
        }

        return list;
    }
}