using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace DotNetInternalsDemo
{
    // --- Câu 1 & 2: Khai báo cấu trúc dữ liệu ---
    public struct PointStruct { public int X; public int Y; }
    public class PointClass { public int X; public int Y; }

    class Program
    {
        // API để nạp font (Câu 5)
        [DllImport("gdi32.dll")]
        private static extern int AddFontResourceEx(string lpszFilename, uint fl, IntPtr pdv);

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== CÂU 1: VALUE VS REFERENCE TYPES ===");
            DemoValueVsReference();

            Console.WriteLine("\n=== CÂU 2: MEMORY LAYOUT & PERFORMANCE ===");
            CompareMemoryAndSpeed();

            Console.WriteLine("\n=== CÂU 5: MEMBERSHIP CARD & FONT INSTALLATION ===");
            PrintMembershipCard("Nguyễn Văn A", "ID-9999", "VIP Platinum");

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }

        // --- Giải quyết Câu 1 ---
        static void DemoValueVsReference()
        {
            // Struct
            PointStruct s1 = new PointStruct { X = 10, Y = 10 };
            PointStruct s2 = s1; 
            s2.X = 99;
            Console.WriteLine($"Struct: s1.X={s1.X}, s2.X={s2.X} (Không thay đổi s1)");

            // Class
            PointClass c1 = new PointClass { X = 10, Y = 10 };
            PointClass c2 = c1;
            c2.X = 99;
            Console.WriteLine($"Class:  c1.X={c1.X}, c2.X={c2.X} (c1 bị thay đổi theo c2)");
        }

        // --- Giải quyết Câu 2 ---
        static void CompareMemoryAndSpeed()
        {
            int count = 1_000_000;

            // Đo mảng Struct
            GC.Collect();
            long memBeforeStruct = GC.GetTotalMemory(true);
            PointStruct[] structArray = new PointStruct[count];
            long memAfterStruct = GC.GetTotalMemory(true);

            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < count; i++) structArray[i].X = i;
            sw.Stop();
            Console.WriteLine($"Mảng Struct: {memAfterStruct - memBeforeStruct:N0} bytes, Time: {sw.ElapsedMilliseconds}ms");

            // Đo mảng Class
            GC.Collect();
            long memBeforeClass = GC.GetTotalMemory(true);
            PointClass[] classArray = new PointClass[count];
            for (int i = 0; i < count; i++) classArray[i] = new PointClass(); // Cần khởi tạo từng đối tượng
            long memAfterClass = GC.GetTotalMemory(true);

            sw.Restart();
            for (int i = 0; i < count; i++) classArray[i].X = i;
            sw.Stop();
            Console.WriteLine($"Mảng Class:  {memAfterClass - memBeforeClass:N0} bytes, Time: {sw.ElapsedMilliseconds}ms");
        }

        // --- Giải quyết Câu 5 ---
        static void PrintMembershipCard(string name, string id, string level)
        {
            string fontFileName = "custom_font.ttf"; // Giả sử tệp font nằm trong cùng thư mục
            
            // Logic cài đặt font
            if (System.IO.File.Exists(fontFileName))
            {
                int result = AddFontResourceEx(fontFileName, 0x10, IntPtr.Zero);
                if (result != 0) Console.WriteLine($"> Đã nạp font {fontFileName} thành công.");
            }
            else
            {
                Console.WriteLine($"> Thông báo: Không tìm thấy tệp {fontFileName}, dùng font mặc định.");
            }

            // In thẻ (Giả lập đồ họa bằng Console)
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("*********************************");
            Console.WriteLine("* MEMBERSHIP CARD          *");
            Console.WriteLine($"* Name: {name,-23} *");
            Console.WriteLine($"* ID:   {id,-23} *");
            Console.WriteLine($"* Rank: {level,-23} *");
            Console.WriteLine("*********************************");
            Console.ResetColor();
        }
    }
}