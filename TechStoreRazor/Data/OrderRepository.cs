using Oracle.ManagedDataAccess.Client;
using System.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Data;

public class OrderRepository
{
    private readonly OracleDb _db;

    public OrderRepository(OracleDb db)
    {
        _db = db;
    }

    public List<DonHang> GetAll()
    {
        var list = new List<DonHang>();
        using var conn = _db.GetConnection();
        conn.Open();

        string sql = @"SELECT MaDH, MaKH, TenKH, NgayDat, TongTien, TrangThai
                       FROM VW_DONHANG_CHITIET
                       ORDER BY MaDH DESC";

        using var cmd = new OracleCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new DonHang
            {
                MaDH = reader.GetDecimal(0),
                MaKH = reader.GetDecimal(1),
                TenKH = reader.GetString(2),
                NgayDat = reader.GetDateTime(3),
                TongTien = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                TrangThai = reader.GetString(5)
            });
        }

        return list;
    }

    public List<DonHang> GetByCustomer(decimal maKH)
    {
        var list = new List<DonHang>();
        using var conn = _db.GetConnection();
        conn.Open();

        string sql = @"SELECT MaDH, MaKH, TenKH, NgayDat, TongTien, TrangThai
                       FROM VW_DONHANG_CHITIET
                       WHERE MaKH = :makh
                       ORDER BY MaDH DESC";

        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(":makh", OracleDbType.Decimal).Value = maKH;

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new DonHang
            {
                MaDH = reader.GetDecimal(0),
                MaKH = reader.GetDecimal(1),
                TenKH = reader.GetString(2),
                NgayDat = reader.GetDateTime(3),
                TongTien = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                TrangThai = reader.GetString(5)
            });
        }

        return list;
    }

    public void CreateOrder(decimal maKH, List<CartItem> cart)
    {
        using var conn = _db.GetConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();

        try
        {
            decimal maDH;

            using (var cmd = new OracleCommand("PR_THEM_DONHANG", conn))
            {
                cmd.Transaction = tran;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("p_MaKH", OracleDbType.Decimal).Value = maKH;
                cmd.Parameters.Add("p_TrangThai", OracleDbType.Varchar2).Value = "MOI";
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new OracleCommand("SELECT MAX(MaDH) FROM DONHANG", conn))
            {
                cmd.Transaction = tran;
                maDH = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            foreach (var item in cart)
            {
                using var cmd = new OracleCommand(
                    "INSERT INTO CHITIETDONHANG(MaDH, MaSP, SoLuong, DonGia) VALUES(:MaDH, :MaSP, :SoLuong, :DonGia)",
                    conn);
                cmd.Transaction = tran;
                cmd.Parameters.Add(":MaDH", OracleDbType.Decimal).Value = maDH;
                cmd.Parameters.Add(":MaSP", OracleDbType.Decimal).Value = item.MaSP;
                cmd.Parameters.Add(":SoLuong", OracleDbType.Int32).Value = item.SoLuong;
                cmd.Parameters.Add(":DonGia", OracleDbType.Decimal).Value = item.Gia;
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new OracleCommand("PR_CAPNHAT_TONGTIEN_DH", conn))
            {
                cmd.Transaction = tran;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("p_MaDH", OracleDbType.Decimal).Value = maDH;
                cmd.ExecuteNonQuery();
            }

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public void UpdateStatusByPackage(decimal maDH, string trangThai)
    {
        using var conn = _db.GetConnection();
        conn.Open();

        using var cmd = new OracleCommand("PKG_STORE.CAPNHAT_TRANGTHAI_DH", conn);
        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        cmd.Parameters.Add("p_MaDH", OracleDbType.Decimal).Value = maDH;
        cmd.Parameters.Add("p_TrangThai", OracleDbType.Varchar2).Value = trangThai;

        cmd.ExecuteNonQuery();
    }
    public List<ChiTietDonHang> GetOrderDetails(decimal maDH)
    {
        var list = new List<ChiTietDonHang>();

        using var conn = _db.GetConnection();
        conn.Open();

        string sql = @"
        SELECT ct.MaDH, ct.MaSP, sp.TenSP, sp.HinhAnh, ct.SoLuong, ct.DonGia
        FROM CHITIETDONHANG ct
        JOIN SANPHAM sp ON ct.MaSP = sp.MaSP
        WHERE ct.MaDH = :MaDH
        ORDER BY ct.MaSP";

        using var cmd = new Oracle.ManagedDataAccess.Client.OracleCommand(sql, conn);
        cmd.Parameters.Add(":MaDH", Oracle.ManagedDataAccess.Client.OracleDbType.Decimal).Value = maDH;

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new ChiTietDonHang
            {
                MaDH = reader.GetDecimal(0),
                MaSP = reader.GetDecimal(1),
                TenSP = reader.GetString(2),
                HinhAnh = reader.IsDBNull(3) ? "/images/products/default.png" : reader.GetString(3),
                SoLuong = Convert.ToInt32(reader.GetDecimal(4)),
                DonGia = reader.GetDecimal(5)
            });
        }

        return list;
    }
}