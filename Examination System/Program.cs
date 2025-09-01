using System.Diagnostics;

namespace Examination_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject sub1 = new(1, "Math");
            sub1.CreateExam();
            Console.Clear();

            char Char;
            do
            {
                Console.WriteLine("Do you want to start the exam (Y|N) ?");

            } while (!(char.TryParse(Console.ReadLine(), out Char) && (Char == 'N' || Char == 'n' || Char == 'Y' || Char == 'y')));

            if (Char == 'Y' || Char == 'y')
            {
                Console.Clear();
                Stopwatch Stopwatch1 = new Stopwatch();
                Stopwatch1.Start();

                sub1.ExamSubject.ShowExam();
                Stopwatch1.Stop();
                Console.WriteLine($"Time = {Stopwatch1.Elapsed}");
            }
            Console.WriteLine("Thank you");
        }
    }
}
