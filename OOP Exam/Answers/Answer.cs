using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Answers
{
    public class Answer
    {
       

        public int answers_id { get; set; }

        public string answers_text { get; set; }

        public override string ToString()
        {
            return $"{answers_id} - {answers_text}";
        }

        public bool COMPARE(int answer)
        {

            return this.answers_id == answer;


        }

    }
}
