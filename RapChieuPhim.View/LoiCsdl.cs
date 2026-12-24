using Microsoft.Data.SqlClient;

namespace RapChieuPhim.View;

internal static class LoiCsdl
{
    // 1205: SQL Server hủy một trong hai giao dịch đang chờ lẫn nhau (deadlock).
    internal static bool BiTranhChap(Exception ex) => ex.GetBaseException() is SqlException { Number: 1205 };
}
