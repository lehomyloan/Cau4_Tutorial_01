using System;

namespace SystemInfoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== THÔNG TIN HỆ THỐNG CỦA BẠN ===");

            // 1. Lấy phiên bản Hệ điều hành
            string osVersion = Environment.OSVersion.ToString();
            
            // 2. Lấy thư mục làm việc hiện tại
            string currentDir = Environment.CurrentDirectory;

            // 3. Lấy thời gian hệ thống hiện tại
            DateTime currentTime = DateTime.Now;

            // In kết quả ra màn hình
            Console.WriteLine($"1. Phiên bản OS: {osVersion}");
            Console.WriteLine($"2. Thư mục hiện tại: {currentDir}");
            Console.WriteLine($"3. Thời gian hệ thống: {currentTime:dd/MM/yyyy HH:mm:ss}");

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}