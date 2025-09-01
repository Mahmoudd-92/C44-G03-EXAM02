using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class MCQ : Question
    {
        public override string Header => "MCQ Question.";
        public MCQ()
        {
            AnswersList = new Answer[4];
        }
        public override void AddQuestion()
        {
            Console.WriteLine(Header);
            do
            {
                Console.WriteLine("Please Enter the question body");
                Body = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(Body));


            Console.WriteLine("Please Enter the choices Of the Question.");
            for (int i = 0; i < AnswersList.Length; i++)
            {
                AnswersList[i] = new Answer() { ID = i + 1 };
                do
                {
                    Console.WriteLine($"Please Enter Choice number {i + 1}.");
                    AnswersList[i].Text = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(AnswersList[i].Text));
            }

            int RightAnswerId;
            do
            {
                Console.WriteLine("Please Enter the right answer id.");
            } while (!(int.TryParse(Console.ReadLine(), out RightAnswerId) && RightAnswerId is 1 or 2 or 3 or 4));
            RightAnswers.ID = RightAnswerId;
            RightAnswers.Text = AnswersList[RightAnswerId - 1].Text;

            int mark;
            do
            {
                Console.WriteLine("Please Enter the mark of the question.");
            } while (!(int.TryParse(Console.ReadLine(), out mark) && mark > 0));
            Mark = mark;

            Console.Clear();
        }


    }
}
