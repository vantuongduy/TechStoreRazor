using Oracle.ManagedDataAccess.Client;
using System.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Data;

public class ProductRepository
{
    private readonly OracleDb _db;

    public ProductRepository(OracleDb db)
    {
        _db = db;
    }

    public List<SanPham> GetAll()
    {
        var list = new List<SanPham>();

        using var conn = _db.GetConnection();
        conn.Open();

        string sql = @"SELECT MaSP, TenSP, Gia, SoLuongTon, ThuongHieu, 
                              MaDanhMuc, TenDanhMuc, MaNCC, TenNCC, HinhAnh
                       FROM VW_SANPHAM
                       ORDER BY MaSP DESC";

        using var cmd = new OracleCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new SanPham
            {
                MaSP = reader.GetDecimal(0),
                TenSP = reader.GetString(1),
                Gia = reader.GetDecimal(2),
                SoLuongTon = reader.GetDecimal(3),
                ThuongHieu = reader.IsDBNull(4) ? "" : reader.GetString(4),
                MaDanhMuc = reader.GetDecimal(5),
                TenDanhMuc = reader.GetString(6),
                MaNCC = reader.GetDecimal(7),
                TenNCC = reader.GetString(8),
                HinhAnh = reader.IsDBNull(9) ? "/images/products/default.png" : reader.GetString(9)
            });
        }

        return list;
    }

    public SanPham? GetById(decimal id)
    {
        using var conn = _db.GetConnection();
        conn.Open();

        string sql = @"SELECT MaSP, TenSP, Gia, SoLuongTon, ThuongHieu, 
                              MaDanhMuc, TenDanhMuc, MaNCC, TenNCC, HinhAnh
                       FROM VW_SANPHAM
                       WHERE MaSP = :id";

        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(":id", OracleDbType.Decimal).Value = id;

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new SanPham
            {
                MaSP = reader.GetDecimal(0),
                TenSP = reader.GetString(1),
                Gia = reader.GetDecimal(2),
                SoLuongTon = reader.GetDecimal(3),
                ThuongHieu = reader.IsDBNull(4) ? "" : reader.GetString(4),
                MaDanhMuc = reader.GetDecimal(5),
                TenDanhMuc = reader.GetString(6),
                MaNCC = reader.GetDecimal(7),
                TenNCC = reader.GetString(8),
                HinhAnh = reader.IsDBNull(9) ? "/images/products/default.png" : reader.GetString(9)
            };
        }

        return null;
    }

    public void Create(SanPham model)
    {
        using var conn = _db.GetConnection();
        conn.Open();

        using var cmd = new OracleCommand("PR_THEM_SANPHAM", conn);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add("p_TenSP", OracleDbType.Varchar2).Value = model.TenSP;
        cmd.Parameters.Add("p_Gia", OracleDbType.Decimal).Value = model.Gia;
        cmd.Parameters.Add("p_SoLuongTon", OracleDbType.Decimal).Value = model.SoLuongTon;
        cmd.Parameters.Add("p_ThuongHieu", OracleDbType.Varchar2).Value = model.ThuongHieu;
        cmd.Parameters.Add("p_MaDanhMuc", OracleDbType.Decimal).Value = model.MaDanhMuc;
        cmd.Parameters.Add("p_MaNCC", OracleDbType.Decimal).Value = model.MaNCC;
        cmd.Parameters.Add("p_HinhAnh", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(model.HinhAnh) ? "/images/products/default.png" : model.HinhAnh;

        cmd.ExecuteNonQuery();
    }

    public void Update(SanPham model)
    {
        using var conn = _db.GetConnection();
        conn.Open();

        string sql = @"UPDATE SANPHAM
                       SET TenSP = :TenSP,
                           Gia = :Gia,
                           SoLuongTon = :SoLuongTon,
                           ThuongHieu = :ThuongHieu,
                           MaDanhMuc = :MaDanhMuc,
                           MaNCC = :MaNCC,
                           HinhAnh = :HinhAnh
                       WHERE MaSP = :MaSP";

        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(":TenSP", OracleDbType.Varchar2).Value = model.TenSP;
        cmd.Parameters.Add(":Gia", OracleDbType.Decimal).Value = model.Gia;
        cmd.Parameters.Add(":SoLuongTon", OracleDbType.Decimal).Value = model.SoLuongTon;
        cmd.Parameters.Add(":ThuongHieu", OracleDbType.Varchar2).Value = model.ThuongHieu;
        cmd.Parameters.Add(":MaDanhMuc", OracleDbType.Decimal).Value = model.MaDanhMuc;
        cmd.Parameters.Add(":MaNCC", OracleDbType.Decimal).Value = model.MaNCC;
        cmd.Parameters.Add(":HinhAnh", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(model.HinhAnh) ? "/images/products/default.png" : model.HinhAnh;
        cmd.Parameters.Add(":MaSP", OracleDbType.Decimal).Value = model.MaSP;

        cmd.ExecuteNonQuery();
    }

    public List<SanPham> GetTop5ByRowNum()
    {
        var list = new List<SanPham>();

        using var conn = _db.GetConnection();
        conn.Open();

        string sql = @"
            SELECT * FROM (
                SELECT MaSP, TenSP, Gia, SoLuongTon, ThuongHieu, 
                       MaDanhMuc, TenDanhMuc, MaNCC, TenNCC, HinhAnh
                FROM VW_SANPHAM
                ORDER BY Gia DESC
            )
            WHERE ROWNUM <= 5";

        using var cmd = new OracleCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new SanPham
            {
                MaSP = reader.GetDecimal(0),
                TenSP = reader.GetString(1),
                Gia = reader.GetDecimal(2),
                SoLuongTon = reader.GetDecimal(3),
                ThuongHieu = reader.IsDBNull(4) ? "" : reader.GetString(4),
                MaDanhMuc = reader.GetDecimal(5),
                TenDanhMuc = reader.GetString(6),
                MaNCC = reader.GetDecimal(7),
                TenNCC = reader.GetString(8),
                HinhAnh = reader.IsDBNull(9) ? "/images/products/default.png" : reader.GetString(9)
            });
        }

        return list;
    }
}