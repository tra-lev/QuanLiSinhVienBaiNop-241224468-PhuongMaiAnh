using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace QuanLiSinhVienBaiNop
{
    internal class StudentValidator
    {
        public bool IsValidScore(double score) => score >= 0 && score <= 10;

        public bool IsValidName(string name) => !string.IsNullOrWhiteSpace(name);

        public bool IsValidEmail(string? email) =>
            string.IsNullOrEmpty(email) || Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$");

        public bool IsUniqueId(string id, List<Student> students) =>
            !students.Any(s => s.MaSinhVien == id);
    }
}
