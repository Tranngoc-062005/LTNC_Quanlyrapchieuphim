namespace RapChieuPhim.Business;

// Các hàm xử lý chuỗi nhóm tự viết, thay cho Trim và Contains có sẵn.
public static class XuLyChuoi
{
    // Bỏ khoảng trắng ở đầu và cuối chuỗi, giữ nguyên khoảng trắng ở giữa.
    public static string CatKhoangTrang(string chuoi)
    {
        // Tìm vị trí ký tự đầu tiên và cuối cùng không phải khoảng trắng.
        int dau = 0;
        int cuoi = chuoi.Length - 1;
        while (dau <= cuoi && LaKhoangTrang(chuoi[dau])) dau++;
        while (cuoi >= dau && LaKhoangTrang(chuoi[cuoi])) cuoi--;

        // Chép các ký tự nằm giữa hai vị trí đó.
        var ketQua = new char[cuoi - dau + 1];
        for (int i = 0; i < ketQua.Length; i++)
            ketQua[i] = chuoi[dau + i];
        return new string(ketQua);
    }

    // Văn bản có chứa từ khóa không? Không phân biệt chữ hoa và chữ thường.
    public static bool ChuaTuKhoa(string vanBan, string tuKhoa)
    {
        // Thử đặt từ khóa vào từng vị trí của văn bản.
        for (int viTri = 0; viTri <= vanBan.Length - tuKhoa.Length; viTri++)
        {
            // Đếm số ký tự khớp liên tiếp kể từ vị trí đang thử.
            int khop = 0;
            while (khop < tuKhoa.Length && GiongNhau(vanBan[viTri + khop], tuKhoa[khop])) khop++;
            if (khop == tuKhoa.Length) return true;
        }
        return false;
    }

    // Hai chuỗi giống hệt nhau, không phân biệt chữ hoa và chữ thường.
    public static bool BangNhau(string a, string b) => a.Length == b.Length && ChuaTuKhoa(a, b);

    private static bool GiongNhau(char a, char b) => char.ToLower(a) == char.ToLower(b);

    // \u00A0 là khoảng trắng không ngắt, hay gặp khi dán chữ từ Word hoặc trang web.
    private static bool LaKhoangTrang(char c) =>
        c == ' ' || c == '\t' || c == '\r' || c == '\n' || c == '\u00A0';
}
