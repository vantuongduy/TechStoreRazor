namespace TechStoreRazor.Helpers;

public static class FormatHelper
{
    public static string ToVnd(decimal amount)
    {
        return string.Format("{0:N0} VNĐ", amount);
    }
}