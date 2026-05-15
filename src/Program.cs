using System;

namespace AlgorithmMastery
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- C# Algorithm Mastery by Nguyen Anh Vu ---");
            
            // 1. Ví dụ tính tổng từ 1 đến n
            int n = 100;
            Console.WriteLine($"Tổng từ 1 đến {n} là: {CalculateSum(n)}");

            // 2. Kiểm tra số nguyên tố
            int checkNum = 29;
            Console.WriteLine($"{checkNum} có phải số nguyên tố? {IsPrime(checkNum)}");

            // 3. Đảo ngược chuỗi
            string text = "Hello World";
            Console.WriteLine($"Chuỗi đảo ngược của '{text}' là: {ReverseString(text)}");
        }

        /// <summary>
        /// Tính tổng từ 1 đến n bằng công thức toán học (Tối ưu O(1))
        /// </summary>
        static long CalculateSum(int n)
        {
            return (long)n * (n + 1) / 2;
        }

        /// <summary>
        /// Kiểm tra số nguyên tố (Tối ưu O(sqrt(n)))
        /// </summary>
        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }

        /// <summary>
        /// Đảo ngược chuỗi sử dụng mảng ký tự
        /// </summary>
        static string ReverseString(string s)
        {
            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }
    }
}