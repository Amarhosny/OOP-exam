using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Questions
{
    internal class True_False : Questions
    {
        public override string Header_question { get; set; }
        public override string Body_question { get; set; }
        public int[] right_answers { get; set; }
        public string[] array_question { get; set; }


        public string[] text_ans;

        public OOP_Exam.Answers.Answers[] a { get; set; }



        public True_False(int NUMS)
        {

            text_ans = new string[NUMS];
            a = new Answers.Answers[2 * NUMS];
            right_answers = new int[NUMS];
            array_question = new string[NUMS];
            int indexer = 0;

            for (int i = 0; i < NUMS; i++)
            {

               

                Console.WriteLine($"ENTER Question number{i + 1}");
                Header_question = Console.ReadLine();

                array_question[i] = Header_question;



                for (int j = 0; j < 2; j++)
                {

                    do
                    {
                        Console.WriteLine($"pleasr enter choice {j + 1}");
                        Body_question = Console.ReadLine();

                    }


                    while (!(string.Equals(Body_question, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(Body_question, "false", StringComparison.OrdinalIgnoreCase)));

                    a[indexer] = new Answers.Answers { answers_text = Body_question, answers_id = j + 1 };
                    indexer++;

                }
                Console.WriteLine("enter right answer");

                int right_id = int.Parse(Console.ReadLine() ?? "0");


                right_answers[i] = right_id;

                for (int k = 0; k < 2; k++)

                    if (a[k].COMPARE(right_id))
                    {
                        text_ans[i] = a[k].answers_text;


                    }



            }




        }
    }
}
