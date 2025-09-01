using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class Practical : Exam
    {
        public Practical(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {

        }
        public override void CreateListOfQuestions()
        {
            ExamQuestions = new MCQ[NumOfQuestions];
            for (int i = 0; i < ExamQuestions?.Length; i++)
            {
                ExamQuestions[i] = new MCQ();
                ExamQuestions[i].AddQuestion();
            }
            Console.Clear();
        }
        public override void ShowExam()
        {
            foreach (var question in ExamQuestions)
            {
                Console.WriteLine(question);
                for (int i = 0; i < NumOfQuestions; i++)
                    Console.WriteLine(question.AnswersList[i]);

                Console.WriteLine("-------------------------------");

                int userAnswerId;
                do
                {
                    Console.WriteLine("Please Enter the right answer id.");
                } while (!(int.TryParse(Console.ReadLine(), out userAnswerId) && userAnswerId is 1 or 2 or 3 or 4));

                question.UserAnswers.ID = userAnswerId;
                question.UserAnswers.Text = question.AnswersList[userAnswerId - 1].Text;
                Console.Clear();

                Console.WriteLine("\t Model Answers");
                for (int i = 0; i < ExamQuestions?.Length; i++)
                {
                    Console.WriteLine($"Question Number {i + 1}:\n\t {ExamQuestions[i].Body}");
                    Console.WriteLine();
                    Console.WriteLine($"The right Answer:\n\t {ExamQuestions[i].RightAnswers.Text}");
                    Console.WriteLine();
                    Console.WriteLine("-------------------------------------------------------");
                }
            }
        }
    }
}
