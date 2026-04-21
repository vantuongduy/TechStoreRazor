using Oracle.ManagedDataAccess.Client;
using System.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Data;

public class AccountRepository
{
    private readonly OracleDb _db;

    public AccountRepository(OracleDb db)
    {
        _db = db;
    }

    public TaiKhoan? Login(string username, string password)
    {
        using var conn = _db.GetConnection();
        conn.Open();

        using var cmd = new OracleCommand(
            "SELECT MaTK, TenDangNhap, MatKhau, VaiTro FROM TAIKHOAN WHERE TenDangNhap = :u AND MatKhau = :p",
            conn);

        cmd.Parameters.Add(":u", OracleDbType.Varchar2).Value = username;
        cmd.Parameters.Add(":p", OracleDbType.Varchar2).Value = password;

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new TaiKhoan
            {
                MaTK = reader.GetDecimal(0),
                TenDangNhap = reader.GetString(1),
                MatKhau = reader.GetString(2),
                VaiTro = reader.GetString(3)
            };
        }

        return null;
    }

    public bool UsernameExists(string username)
    {
        using var conn = _db.GetConnection();
        conn.Open();

        using var cmd = new OracleCommand(
            "SELECT COUNT(*) FROM TAIKHOAN WHERE TenDangNhap = :u",
            conn);

        cmd.Parameters.Add(":u", OracleDbType.Varchar2).Value = username;
        var count = Convert.ToInt32(cmd.ExecuteScalar());
        return count > 0;
    }

    public void Register(RegisterInput input)
    {
        using var conn = _db.GetConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();

        try
        {
            decimal maTK;
            decimal maKH;

            using (var cmd = new OracleCommand(
                "INSERT INTO TAIKHOAN(MaTK, TenDangNhap, MatKhau, VaiTro) VALUES(NULL, :u, :p, 'USER')",
                conn))
            {
                cmd.Transaction = tran;
                cmd.Parameters.Add(":u", OracleDbType.Varchar2).Value = input.TenDangNhap;
                cmd.Parameters.Add(":p", OracleDbType.Varchar2).Value = input.MatKhau;
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new OracleCommand(
                "SELECT MAX(MaTK) FROM TAIKHOAN",
                conn))
            {
                cmd.Transaction = tran;
                maTK = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            using (var cmd = new OracleCommand(
                "INSERT INTO KHACHHANG(MaKH, TenKH, SDT, Email, DiaChi, MaTK) VALUES(NULL, :ten, :sdt, :email, :dc, :matk)",
                conn))
            {
                cmd.Transaction = tran;
                cmd.Parameters.Add(":ten", OracleDbType.Varchar2).Value = input.TenKH;
                cmd.Parameters.Add(":sdt", OracleDbType.Varchar2).Value = input.SDT;
                cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = input.Email;
                cmd.Parameters.Add(":dc", OracleDbType.Varchar2).Value = input.DiaChi;
                cmd.Parameters.Add(":matk", OracleDbType.Decimal).Value = maTK;
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new OracleCommand(
                "SELECT MAX(MaKH) FROM KHACHHANG",
                conn))
            {
                cmd.Transaction = tran;
                maKH = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public KhachHang? GetCustomerByAccountId(decimal maTK)
    {
        using var conn = _db.GetConnection();
        conn.Open();

        using var cmd = new OracleCommand(
            "SELECT MaKH, TenKH, SDT, Email, DiaChi FROM KHACHHANG WHERE MaTK = :matk",
            conn);

        cmd.Parameters.Add(":matk", OracleDbType.Decimal).Value = maTK;

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new KhachHang
            {
                MaKH = reader.GetDecimal(0),
                TenKH = reader.GetString(1),
                SDT = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Email = reader.IsDBNull(3) ? "" : reader.GetString(3),
                DiaChi = reader.IsDBNull(4) ? "" : reader.GetString(4)
            };
        }

        return null;
    }
}