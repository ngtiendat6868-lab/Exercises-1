using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;
            do
            {
                Console.WriteLine("\n========= MENU BAI TAP (C# Version) =========");
                Console.WriteLine("1. Add / Sum Two Numbers");
                Console.WriteLine("2. Swap Values of Two Variables");
                Console.WriteLine("3. Multiply Two Floating Point Numbers");
                Console.WriteLine("4. Convert Feet to Meter");
                Console.WriteLine("5. Convert Celsius to Fahrenheit and vice versa");
                Console.WriteLine("6. Find Size of Data Types");
                Console.WriteLine("7. Print ASCII Value");
                Console.WriteLine("8. Calculate Area of Circle");
                Console.WriteLine("9. Calculate Area of Square");
                Console.WriteLine("10. Convert Days to Years, Weeks and Days");
                Console.WriteLine("0. Thoat");
                Console.Write("Nhap lua chon (0-10): ");

                if (!int.TryParse(Console.ReadLine(), out choice)) continue;

                switch (choice)
                {
                    case 1:
                        Console.Write("Nhap so 1: "); double a = double.Parse(Console.ReadLine());
                        Console.Write("Nhap so 2: "); double b = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Tong: {a + b}");
                        break;
                    case 2:
                        Console.Write("Nhap x: "); int x = int.Parse(Console.ReadLine());
                        Console.Write("Nhap y: "); int y = int.Parse(Console.ReadLine());
                        int temp = x; x = y; y = temp;
                        Console.WriteLine($"Sau khi hoan doi: x = {x}, y = {y}");
                        break;
                    case 3:
                        Console.Write("Nhap so thuc 1: "); float f1 = float.Parse(Console.ReadLine());
                        Console.Write("Nhap so thuc 2: "); float f2 = float.Parse(Console.ReadLine());
                        Console.WriteLine($"Tich: {f1 * f2}");
                        break;
                    case 4:
                        Console.Write("Nhap Feet: "); double feet = double.Parse(Console.ReadLine());
                        Console.WriteLine($"{feet} feet = {feet * 0.3048} m");
                        break;
                    case 5:
                        Console.Write("1. C->F | 2. F->C: "); int sub = int.Parse(Console.ReadLine());
                        Console.Write("Nhap gia tri: "); double t = double.Parse(Console.ReadLine());
                        if (sub == 1) Console.WriteLine($"Do F: {(t * 9 / 5) + 32}");
                        else Console.WriteLine($"Do C: {(t - 32) * 5 / 9}");
                        break;
                    case 6:
                        Console.WriteLine($"Size of char: {sizeof(char)} bytes"); // Trong C# char là 2 bytes (Unicode)
                        Console.WriteLine($"Size of int: {sizeof(int)} bytes");
                        Console.WriteLine($"Size of float: {sizeof(float)} bytes");
                        Console.WriteLine($"Size of double: {sizeof(double)} bytes");
                        break;
                    case 7:
                        Console.Write("Nhap ky tu: "); char c = Console.ReadKey().KeyChar;
                        Console.WriteLine($"\nASCII: {(int)c}");
                        break;
                    case 8:
                        Console.Write("Nhap ban kinh: "); double r = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Dien tich: {Math.PI * r * r}");
                        break;
                    case 9:
                        Console.Write("Nhap canh: "); double s = double.Parse(Console.ReadLine());
                        Console.WriteLine($"Dien tich: {s * s}");
                        break;
                    case 10:
                        Console.Write("Nhap so ngay: "); int td = int.Parse(Console.ReadLine());
                        Console.WriteLine($"{td / 365} nam, {(td % 365) / 7} tuan, {(td % 365) % 7} ngay");
                        break;
                }
            } while (choice != 0);
        }
    }
}
