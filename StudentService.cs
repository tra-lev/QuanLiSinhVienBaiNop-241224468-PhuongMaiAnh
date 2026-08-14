using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLiSinhVienBaiNop
{
    internal class StudentService
    {
        private List<Student> students = new List<Student>();
        private StudentValidator validator = new StudentValidator();

        public List<Student> GetAll() => students;

        public bool AddStudent(Student student)
        {
            if (!validator.IsUniqueId(student.MaSinhVien, students)) return false;
            students.Add(student);
            return true;
        }

        public Student? FindById(string id) =>
            students.FirstOrDefault(s => s.MaSinhVien.Equals(id, StringComparison.OrdinalIgnoreCase));

        public List<Student> FindByName(string name) =>
            students.Where(s => s.HoTen.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

        public bool UpdateStudent(Student updatedStudent)
        {
            var existing = FindById(updatedStudent.MaSinhVien);
            if (existing == null) return false;

            existing.HoTen = updatedStudent.HoTen;
            existing.NgaySinh = updatedStudent.NgaySinh;
            existing.GioiTinh = updatedStudent.GioiTinh;
            existing.Email = updatedStudent.Email;
            existing.SoDienThoai = updatedStudent.SoDienThoai;
            existing.NganhHoc = updatedStudent.NganhHoc;
            existing.DiemTrungBinh = updatedStudent.DiemTrungBinh;
            existing.TrangThaiHocTap = updatedStudent.TrangThaiHocTap;
            return true;
        }

        public bool DeleteStudent(string id)
        {
            var student = FindById(id);
            if (student == null) return false;
            students.Remove(student);
            return true;
        }

        public List<Student> SortByName() => students.OrderBy(s => s.HoTen).ToList();

        public List<Student> SortByGPA() => students.OrderByDescending(s => s.DiemTrungBinh).ToList();

        public List<Student> GetStudentsScore8OrAbove() => students.Where(s => s.DiemTrungBinh >= 8.0).ToList();

        public List<Student> GetTopStudents()
        {
            if (!students.Any()) return new List<Student>();
            double maxGPA = students.Max(s => s.DiemTrungBinh);
            return students.Where(s => s.DiemTrungBinh == maxGPA).ToList();
        }

        public double CalculateAverageGPA() => students.Any() ? students.Average(s => s.DiemTrungBinh) : 0;

        public Dictionary<string, int> GetStatsByMajor() =>
            students.GroupBy(s => s.NganhHoc).ToDictionary(g => g.Key, g => g.Count());

        public Dictionary<string, int> GetStatsByStatus() =>
            students.GroupBy(s => s.TrangThaiHocTap).ToDictionary(g => g.Key, g => g.Count());
    }
}
