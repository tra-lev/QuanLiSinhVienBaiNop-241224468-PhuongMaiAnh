using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLiSinhVienBaiNop
{
    internal class MenuManager
    {
        private StudentService service = new StudentService();
        private StudentConsoleView view = new StudentConsoleView();

        public void Run()
        {
            string choice;
            do
            {
                Console.WriteLine("\n=== QUẢN LÝ SINH VIÊN ===");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Hiển thị danh sách");
                Console.WriteLine("3. Tìm sinh viên theo mã");
                Console.WriteLine("4. Tìm gần đúng theo họ tên");
                Console.WriteLine("5. Cập nhật sinh viên");
                Console.WriteLine("6. Xóa sinh viên");
                Console.WriteLine("7. Sắp xếp theo họ tên");
                Console.WriteLine("8. Sắp xếp theo điểm trung bình");
                Console.WriteLine("9. Hiển thị sinh viên có điểm từ 8 trở lên");
                Console.WriteLine("10. Hiển thị sinh viên có điểm cao nhất");
                Console.WriteLine("11. Tính điểm trung bình toàn bộ sinh viên");
                Console.WriteLine("12. Thống kê sinh viên theo ngành");
                Console.WriteLine("13. Thống kê sinh viên theo trạng thái");
                Console.WriteLine("0. Thoát");
                Console.Write("Nhập lựa chọn của bạn: ");

                choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        var newStudent = view.ReadStudentInput();
                        if (service.AddStudent(newStudent)) view.ShowMessage("Thêm thành công!");
                        else view.ShowMessage("Lỗi: Mã sinh viên đã tồn tại!");
                        break;
                    case "2":
                        view.DisplayStudents(service.GetAll());
                        break;
                    case "3":
                        Console.Write("Nhập mã SV cần tìm: ");
                        var found = service.FindById(Console.ReadLine() ?? "");
                        if (found != null) view.DisplayStudent(found);
                        else view.ShowMessage("Không tìm thấy sinh viên!");
                        break;
                    case "4":
                        Console.Write("Nhập tên cần tìm: ");
                        view.DisplayStudents(service.FindByName(Console.ReadLine() ?? ""));
                        break;
                    case "5":
                        Console.Write("Nhập mã SV cần cập nhật: ");
                        string updateId = Console.ReadLine() ?? "";
                        if (service.FindById(updateId) == null)
                        {
                            view.ShowMessage("Lỗi: Sinh viên không tồn tại!");
                            break;
                        }
                        if (service.UpdateStudent(view.ReadStudentInput(true, updateId)))
                            view.ShowMessage("Cập nhật thành công!");
                        break;
                    case "6":
                        Console.Write("Nhập mã SV cần xóa: ");
                        if (service.DeleteStudent(Console.ReadLine() ?? "")) view.ShowMessage("Xóa thành công!");
                        else view.ShowMessage("Lỗi: Sinh viên không tồn tại!");
                        break;
                    case "7":
                        view.DisplayStudents(service.SortByName());
                        break;
                    case "8":
                        view.DisplayStudents(service.SortByGPA());
                        break;
                    case "9":
                        view.DisplayStudents(service.GetStudentsScore8OrAbove());
                        break;
                    case "10":
                        view.DisplayStudents(service.GetTopStudents());
                        break;
                    case "11":
                        view.ShowMessage($"Điểm trung bình toàn khóa: {service.CalculateAverageGPA():0.00}");
                        break;
                    case "12":
                        foreach (var stat in service.GetStatsByMajor())
                            view.ShowMessage($"Ngành {stat.Key}: {stat.Value} SV");
                        break;
                    case "13":
                        foreach (var stat in service.GetStatsByStatus())
                            view.ShowMessage($"Trạng thái '{stat.Key}': {stat.Value} SV");
                        break;
                    case "0":
                        view.ShowMessage("Thoát chương trình.");
                        break;
                    default:
                        view.ShowMessage("Lựa chọn không hợp lệ!");
                        break;
                }
            } while (choice != "0");
        }
    }
}
