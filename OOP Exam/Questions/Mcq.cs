using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Questions
{
    internal  class Mcq : Questions
    {
        public override string Header_question { get; set; }
        public override string Body_question { get; set; }
        public string[] array_question { get; set; }

        public string My_answer;
        public string[] text_ans;


        public OOP_Exam.Answers.Answers[] a { get; set; }
        public int[] right_answers;


        public Mcq(int NUMS)
        {

            a = new Answers.Answers[4 * NUMS];

            text_ans = new string[NUMS];
            right_answers = new int[NUMS];
            array_question = new string[NUMS];
            int indexer = 0;


            for (int i = 0; i < NUMS; i++)
            {

                Console.WriteLine($"ENTER Question number{i + 1}");
                Header_question = Console.ReadLine() ?? "not valid";

                array_question[i] = Header_question;

                ;
                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine($"pleasr enter choice {j + 1}");
                    Body_question = Console.ReadLine() ?? "No Corret Answer";


                    a[indexer] = new Answers.Answers { answers_text = Body_question, answers_id = j + 1 };
                    indexer++;

                }

                bool is_valid;
                int right_id;
                do
                {
                    Console.WriteLine("enter right answer");
                    is_valid = int.TryParse(Console.ReadLine(), out right_id);
                }
                while (!(is_valid) || !(right_id > 0 && right_id <= 4));





                right_answers[i] = right_id;
                for (int k = 0; k < 4; k++)

                    if (a[k].COMPARE(right_id))
                    {
                        text_ans[i] = a[k].answers_text;


                    }

            }

        }


    }
}
