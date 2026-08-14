namespace QuanLiSinhVienBaiNop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bai tap quan li sinh vien");
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            MenuManager menuManager = new MenuManager();
            menuManager.Run();
        }
    }
}
