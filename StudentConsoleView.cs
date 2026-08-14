using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLiSinhVienBaiNop
{
    internal class StudentConsoleView
    {
        private StudentValidator validator = new StudentValidator();

        public void ShowMessage(string message) => Console.WriteLine(message);

        public void DisplayStudent(Student student)
        {
            Console.WriteLine($"Mã SV: {student.MaSinhVien} | Họ tên: {student.HoTen} | Ngày sinh: {student.NgaySinh:dd/MM/yyyy} | Giới tính: {student.GioiTinh} | Email: {student.Email} | SĐT: {student.SoDienThoai} | Ngành: {student.NganhHoc} | ĐTB: {student.DiemTrungBinh:0.0} | Trạng thái: {student.TrangThaiHocTap}");
        }

        public void DisplayStudents(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Danh sách trống.");
                return;
            }
            foreach (var s in students) DisplayStudent(s);
        }

        public Student ReadStudentInput(bool isUpdate = false, string? existingId = null)
        {
            Student student = new Student();

            if (!isUpdate)
            {
                Console.Write("Nhập mã sinh viên: ");
                student.MaSinhVien = Console.ReadLine() ?? "";
            }
            else
            {
                student.MaSinhVien = existingId!;
            }

            while (true)
            {
                Console.Write("Nhập họ tên: ");
                student.HoTen = Console.ReadLine() ?? "";
                if (validator.IsValidName(student.HoTen)) break;
                Console.WriteLine("Lỗi: Họ tên không được để trống!");
            }

            Console.Write("Nhập ngày sinh (yyyy-mm-dd): ");
            DateTime.TryParse(Console.ReadLine(), out DateTime dob);
            student.NgaySinh = dob;

            Console.Write("Nhập giới tính: ");
            student.GioiTinh = Console.ReadLine() ?? "";

            while (true)
            {
                Console.Write("Nhập email: ");
                student.Email = Console.ReadLine();
                if (validator.IsValidEmail(student.Email)) break;
                Console.WriteLine("Lỗi: Email không đúng định dạng!");
            }

            Console.Write("Nhập số điện thoại: ");
            student.SoDienThoai = Console.ReadLine();

            Console.Write("Nhập ngành học: ");
            student.NganhHoc = Console.ReadLine() ?? "";

            while (true)
            {
                Console.Write("Nhập điểm trung bình (0-10): ");
                if (double.TryParse(Console.ReadLine(), out double gpa) && validator.IsValidScore(gpa))
                {
                    student.DiemTrungBinh = gpa;
                    break;
                }
                Console.WriteLine("Lỗi: Điểm phải là số và nằm trong khoảng 0 đến 10!");
            }

            Console.Write("Nhập trạng thái học tập (Enter để bỏ qua - mặc định 'Đang học'): ");
            string status = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(status)) student.TrangThaiHocTap = status;

            return student;
        }
    }
}
