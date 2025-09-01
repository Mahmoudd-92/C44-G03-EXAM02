using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public abstract class Question
    {

        public abstract string Header { get; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] AnswersList { get; set; }
        public Answer RightAnswers { get; set; }
        public Answer UserAnswers { get; set; }

        public Question()
        {
            RightAnswers = new Answer();
            UserAnswers = new Answer();
        }

        public abstract void AddQuestion();

        public override string ToString() => $"{Header}\t Mark: {Mark}\n"
                                                + $"\n{Body}\n";
    }
}
