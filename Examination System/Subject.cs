using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Exam ExamSubject { get; set; }

        public Subject(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public void CreateExam()
        {
            int ExamType, Time, NumOfQuestions;

            do
            {
                Console.WriteLine("Please Choose the Exam type:\n\t 1- Practical \n\t 2- Final");
            } while (!(int.TryParse(Console.ReadLine(), out ExamType) && (ExamType is 1 or 2)));

            do
            {
                Console.WriteLine("Enter the Exam Time From (30 minutes to 180 minutes).");
            } while (!(int.TryParse(Console.ReadLine(), out Time) && (Time >= 30 && Time <= 180)));

            do
            {
                Console.WriteLine("Enter the Number of questions.");
            } while (!(int.TryParse(Console.ReadLine(), out NumOfQuestions) && (NumOfQuestions > 0)));

            if (ExamType == 1)
                ExamSubject = new Practical(Time, NumOfQuestions);
            else
                ExamSubject = new Final(Time, NumOfQuestions);
            Console.Clear();
            ExamSubject.CreateListOfQuestions();
        }
    }
}
