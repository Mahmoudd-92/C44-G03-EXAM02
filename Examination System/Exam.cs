using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public abstract class Exam
    {
        public int Time { get; set; }
        public int NumOfQuestions { get; set; }
        public Question[] ExamQuestions { get; set; }

        public Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumOfQuestions = numberOfQuestions;
        }
        public abstract void ShowExam();
        public abstract void CreateListOfQuestions();

    }
}
