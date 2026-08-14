using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLiSinhVienBaiNop
{
    internal class Student
    {
        public string MaSinhVien { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? SoDienThoai { get; set; }
        public string NganhHoc { get; set; } = string.Empty;
        public double DiemTrungBinh { get; set; }
        public string TrangThaiHocTap { get; set; } = "Đang học";
    }
}
