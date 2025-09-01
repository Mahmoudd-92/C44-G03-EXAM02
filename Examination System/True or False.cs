using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class True_or_False : Question
    {
        public override string Header => $"True or False Question.";

        public True_or_False()
        {
            AnswersList = new Answer[2];
            AnswersList[0] = new Answer(1, "True");
            AnswersList[1] = new Answer(2, "False");
        }
        public override void AddQuestion()
        {
            Console.WriteLine(Header);

            do
            {
                Console.WriteLine("Please Enter the question body");
                Body = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(Body));

            int RightAnswerId;
            do
            {
                Console.WriteLine("Please choose the right answer (1 => True) / (2 => False).");
            } while (!(int.TryParse(Console.ReadLine(), out RightAnswerId) && RightAnswerId is 1 or 2));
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
