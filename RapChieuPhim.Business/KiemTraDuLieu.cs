using System.ComponentModel.DataAnnotations;

namespace RapChieuPhim.Business;

// Data Annotations không tự chạy trong WinForms, nên Business chủ động gọi Validator.
internal static class KiemTraDuLieu
{
    internal static void BaoDamHopLe(object doiTuong)
    {
        var loi = new List<ValidationResult>();
        if (!Validator.TryValidateObject(doiTuong, new ValidationContext(doiTuong), loi, validateAllProperties: true))
            throw new ArgumentException(string.Join(Environment.NewLine, loi.Select(l => l.ErrorMessage)));
    }
}
