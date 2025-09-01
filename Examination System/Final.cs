using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class Final : Exam
    {
        public Final(int time, int numberOfQuestions) : base(time, numberOfQuestions)
        {

        }

        public override void CreateListOfQuestions()
        {
            ExamQuestions = new Question[NumOfQuestions];
            for (int i = 0; i < ExamQuestions?.Length; i++)
            {
                int QuestionType;
                do
                {
                    Console.WriteLine("Choose the question type:- \n\t 1- MCQ \n\t 2- For True or False");
                } while (!(int.TryParse(Console.ReadLine(), out QuestionType) && QuestionType is 1 or 2));
                Console.Clear();

                if (QuestionType == 1)
                {
                    ExamQuestions[i] = new MCQ();
                    ExamQuestions[i].AddQuestion();
                }
                else
                {
                    ExamQuestions[i] = new True_or_False();
                    ExamQuestions[i].AddQuestion();
                }
            }
        }
        public override void ShowExam()
        {
            foreach (var question in ExamQuestions)
            {
                Console.WriteLine(question);

                for (int i = 0; i < question?.AnswersList?.Length; i++)
                    Console.WriteLine(question.AnswersList[i]);
                int userAnswerId;
                if (question?.GetType() == typeof(MCQ))
                {
                    do
                    {
                        Console.WriteLine("Please Enter the right answer id.");
                    } while (!(int.TryParse(Console.ReadLine(), out userAnswerId) && userAnswerId is 1 or 2 or 3 or 4));
                }
                else
                {
                    do
                    {
                        Console.WriteLine("Choose the right answer ID (1 => True) / (2 => False).");
                    } while (!(int.TryParse(Console.ReadLine(), out userAnswerId) && userAnswerId is 1 or 2));
                }
                question.UserAnswers.ID = userAnswerId;

                question.UserAnswers.Text = question.AnswersList[userAnswerId - 1].Text;
            }

            Console.Clear();

            int grade = 0, Total = 0;


            for (int i = 0; i < ExamQuestions?.Length; i++)
            {
                Total += ExamQuestions[i].Mark;
                if (ExamQuestions[i].UserAnswers.ID == ExamQuestions[i].RightAnswers.ID &&
                    ExamQuestions[i].UserAnswers.Text == ExamQuestions[i].RightAnswers.Text)
                {
                    grade += ExamQuestions[i].Mark;
                }

                Console.WriteLine($"Question {i + 1} : {ExamQuestions[i].Body}");
                Console.WriteLine($"Your Answer => {ExamQuestions[i].UserAnswers.Text}");
                Console.WriteLine();
                Console.WriteLine($"The right Answer => {ExamQuestions[i].RightAnswers.Text}");
            }
            Console.WriteLine($"Your Grade is {grade} out of {Total}.");
        }
    }
}