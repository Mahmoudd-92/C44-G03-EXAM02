using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination_System
{
    public class Answer
    {
        public int ID  { get; set; }
        public string Text  { get; set; }

        public Answer(int id, string text)
        {
            ID = id;
            Text = text;
        }
        public Answer()
        {

        }

        public override string ToString()  => $"{ID}. {Text}";
    }
}
