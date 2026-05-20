using System;

namespace MiniStudentSystem
{
    class Program
    {
        //  Global o'zgaruvchilar (Variables)
        static int studentCount = 0;          // Student counter
        static string lastStudentName  = "";  // Save last student
        static int    lastStudentAge   = 0;
        static double lastStudentScore = 0;

        static void Main(string[] args)
        {
            // ── Console dizayni ──────────────────────────────────────
            Console.Title = "Mini Student System";
            Console.ForegroundColor = ConsoleColor.Cyan;
            PrintBanner();
            Console.ResetColor();

            // ============================================================
            //  1-QISM — LOGIN SYSTEM  (do-while + bool + string)
            // ============================================================
            string correctUsername = "admin";
            string correctPassword = "1234";

            bool isLoggedIn   = false;   // bool ishlatildi
            int  loginAttempt = 0;
            int  maxAttempts  = 3;       // Login attempt limit

            do
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\n  Username: ");
                Console.ResetColor();
                string username = Console.ReadLine();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("  Password: ");
                Console.ResetColor();
                string password = Console.ReadLine();

                loginAttempt++;

                // string.Equals — string ishlatildi
                if (username == correctUsername && password == correctPassword)
                {
                    isLoggedIn = true;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n  ✔  Welcome Admin!\n");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    int remaining = maxAttempts - loginAttempt;

                    if (remaining > 0)
                        Console.WriteLine($"\n  ✖  Wrong login! Attempts left: {remaining}\n");
                    else
                        Console.WriteLine("\n  ✖  Too many wrong attempts. Program closed.");

                    Console.ResetColor();

                    // 3 ta urinishdan keyin chiqamiz
                    if (loginAttempt >= maxAttempts)
                    {
                        Environment.Exit(0);
                    }
                }

            } while (!isLoggedIn);   // do-while ishlatildi

            // ============================================================
            //  2-QISM — MAIN MENU  (switch + while)
            // ============================================================
            bool running = true;

            while (running)            // while ishlatildi
            {
                ShowMenu();

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("  Your choice: ");
                Console.ResetColor();
                string input = Console.ReadLine();

                // Wrong menu number validation
                if (!int.TryParse(input, out int choice))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n  ✖  Please enter a valid number!\n");
                    Console.ResetColor();
                    continue;
                }

                switch (choice)        // switch ishlatildi
                {
                    case 1:
                        AddStudent();
                        break;

                    case 2:
                        ShowAverage();
                        break;

                    case 3:
                        CheckPassFail();
                        break;

                    case 4:
                        EvenOrOdd();
                        break;

                    case 5:
                        running = false;           // loop ni to'xtatamiz
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("\n  ══════════════════════════════");
                        Console.WriteLine("      Program finished. Bye!");
                        Console.WriteLine("  ══════════════════════════════\n");
                        Console.ResetColor();
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n  ✖  Invalid option! Choose 1-5.\n");
                        Console.ResetColor();
                        break;
                }
            }
        }

        // ============================================================
        //  3-QISM — ADD STUDENT
        // ============================================================
        static void AddStudent()
        {
            SectionHeader("ADD STUDENT");

            Console.Write("  Student Name  : ");
            string name = Console.ReadLine();      // string

            Console.Write("  Student Age   : ");
            int age = int.Parse(Console.ReadLine());  // int, operators

            Console.Write("  Student Score : ");
            double score = double.Parse(Console.ReadLine()); // double

            // Ma'lumotlarni saqlaymiz (Save last student)
            lastStudentName  = name;
            lastStudentAge   = age;
            lastStudentScore = score;
            studentCount++;           // Student counter

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n  ✔  Student added successfully!\n");
            Console.ResetColor();

            // Chiroyli format
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ┌──────────────────────────────┐");
            Console.WriteLine($"  │  Name  : {name,-21}│");
            Console.WriteLine($"  │  Age   : {age,-21}│");
            Console.WriteLine($"  │  Score : {score,-21}│");
            Console.WriteLine($"  │  #No   : {studentCount,-21}│");
            Console.WriteLine("  └──────────────────────────────┘\n");
            Console.ResetColor();
        }

        // ============================================================
        //  4-QISM — SHOW AVERAGE  (arithmetic operators)
        // ============================================================
        static void ShowAverage()
        {
            SectionHeader("SHOW AVERAGE");

            Console.Write("  Math    score: ");
            double math = double.Parse(Console.ReadLine());

            Console.Write("  English score: ");
            double english = double.Parse(Console.ReadLine());

            Console.Write("  Physics score: ");
            double physics = double.Parse(Console.ReadLine());

            // Arithmetic operators: + va /
            double average = (math + english + physics) / 3;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  Average: {Math.Round(average, 2)}\n");  // Math class
            Console.ResetColor();
        }

        // ============================================================
        //  5-QISM — PASS OR FAIL  (if / else if / else)
        // ============================================================
        static void CheckPassFail()
        {
            SectionHeader("PASS OR FAIL");

            Console.Write("  Enter score (0-100): ");
            int score = int.Parse(Console.ReadLine());

            if (score >= 70)                      // if
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n  Result: PASS ✔\n");
            }
            else if (score >= 50)                 // else if
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n  Result: GOOD 👍\n");
            }
            else                                  // else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  Result: FAIL ✖\n");
            }

            Console.ResetColor();
        }

        // ============================================================
        //  6-QISM — EVEN OR ODD  (% operator)
        // ============================================================
        static void EvenOrOdd()
        {
            SectionHeader("EVEN OR ODD");

            Console.Write("  Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            // % (modulo) operator ishlatildi
            if (number % 2 == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n  Even number ✔\n");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("\n  Odd number\n");
            }

            Console.ResetColor();
        }

        // ============================================================
        //  HELPER METHODS
        // ============================================================
        static void PrintBanner()
        {
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════╗");
            Console.WriteLine("  ║      MINI STUDENT SYSTEM v1.0    ║");
            Console.WriteLine("  ╚══════════════════════════════════╝");
            Console.WriteLine("          Please log in to continue\n");
        }

        static void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ┌──────────────────────────────┐");
            Console.WriteLine("  │          MAIN MENU           │");
            Console.WriteLine("  ├──────────────────────────────┤");
            Console.WriteLine("  │  1.  Add Student             │");
            Console.WriteLine("  │  2.  Show Average            │");
            Console.WriteLine("  │  3.  Check Pass or Fail      │");
            Console.WriteLine("  │  4.  Even or Odd             │");
            Console.WriteLine("  │  5.  Exit                    │");
            Console.WriteLine("  └──────────────────────────────┘");
            Console.ResetColor();
        }

        static void SectionHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\n  ── {title} ──────────────────────\n");
            Console.ResetColor();
        }
    }
}