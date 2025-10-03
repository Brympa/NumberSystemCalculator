using System;
using System.Numerics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolChepuha
{
    internal class SistemiSchislenia
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n----КАЛЬКУЛЯТОР СИСТЕМ СЧИСЛЕНИЯ----");

                try
                {
                    Console.Write("Введите исходное число: ");
                    string baseNumber = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(baseNumber))
                    {
                        Console.WriteLine("Число не может быть пустым");
                        continue;
                    }

                    Console.Write("Из какой системы переводим (2-36): ");
                    string fromNumberSystem = Console.ReadLine();

                    if (!int.TryParse(fromNumberSystem, out int intFromNumberSystem) || intFromNumberSystem < 2 || intFromNumberSystem > 36)
                    {
                        Console.WriteLine("Система счисления должна быть числом от 2 до 36");
                        continue;
                    }

                    if (!IsValidNumberForBaseNumber(baseNumber, intFromNumberSystem))
                    {
                        Console.WriteLine($"Число {baseNumber} не соответствует системе счисления {intFromNumberSystem}");
                        continue;
                    }

                    Console.Write("В какую систему переводим (2-36): ");
                    string toNumberSystem = Console.ReadLine();

                    if (!int.TryParse(toNumberSystem, out int intToNumberSystem) || intToNumberSystem < 2 || intToNumberSystem > 36)
                    {
                        Console.WriteLine("Система счисления должна быть числом от 2 до 36");
                        continue;
                    }

                    string result = ConvertNumberSystem(baseNumber, intFromNumberSystem, intToNumberSystem);

                    Console.WriteLine($"\nРезультат: {baseNumber} ({intFromNumberSystem}) = {result} ({intToNumberSystem})");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        static bool IsValidNumberForBaseNumber(string number, int fromNumberSystem)
        {
            if (string.IsNullOrEmpty(number)) return false;

            string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".Substring(0, fromNumberSystem);

            foreach (char c in number.ToUpper())
            {
                if (alphabet.IndexOf(c) == -1) return false;
            }

            return true;
        }

        static string ConvertNumberSystem(string number, int fromNumberSystem, int toNumberBase)
        {
            BigInteger decimalNumber = ConvertToDecimal(number.ToUpper(), fromNumberSystem);

            return ConvertFromDecimal(decimalNumber, toNumberBase);
        }

        static BigInteger ConvertToDecimal(string number, int fromNumberSystem)
        {
            BigInteger result = 0;
            BigInteger power = 1;

            string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            for (int i = number.Length - 1; i >= 0; i--)
            {
                char digit = number[i];
                int digitValue = alphabet.IndexOf(digit);

                if (!(digitValue == -1 || digitValue >= fromNumberSystem))
                {
                    result += digitValue * power;
                    power *= fromNumberSystem;
                }
            }

            return result;
        }

        static string ConvertFromDecimal(BigInteger number, int toNumberBase)
        {
            if (number == 0) return "0";

            string result = "";
            string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            while (number > 0)
            {
                BigInteger remains = number % toNumberBase;
                result = alphabet[(int)remains] + result;
                number /= toNumberBase;
            }

            return result;
        }
    }
}
