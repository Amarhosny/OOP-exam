using OOP_Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Exam
{
    internal class Practical : Exam
    {
        private Mcq m;
        private OOP_Exam.Answers.Answers Answers;
        private OOP_Exam.Answers.UserAnswers userAnswers;



        public Practical()
        {



            Numbers = 1;

            show_func();
            Answers = new Answers.Answers();

        }

        public override void show_func()
        {


            bool is_valid2;
            int num_of_each;
            do
            {
                Console.WriteLine("enter numbers od question");
                is_valid2 = int.TryParse(Console.ReadLine(), out num_of_each);


            }
            while (!is_valid2 || !(num_of_each > 0 && num_of_each <= 10));



            m = new Mcq(num_of_each);



        }
        public override void show_exam()
        {
            start_Time = DateTime.Now;
            Console.WriteLine("lets show");

            userAnswers = new OOP_Exam.Answers.UserAnswers(); int index_choices = 0;
            int index_right_answer = 0;
            int grade = 0;
            //---------------
            int my_index_answer = 0;



            for (int j = 0; j < m.array_question.Length; j++)
            {
                Console.WriteLine(m.array_question[j]);

                for (int i = 0; i < 4; i++)
                {

                    Console.WriteLine(m.a[index_choices]);
                    index_choices++;
                }

                Console.WriteLine("Chosee one correct answer");
                int answer_id = int.Parse(Console.ReadLine());
                if (m.right_answers[index_right_answer] == answer_id)
                {


                    grade++;

                }
                index_right_answer++;


                for (int k = 0; k < 4; k++)
                {
                    if (m.a[my_index_answer].COMPARE(answer_id))
                    {
                        userAnswers.my[j] = m.a[my_index_answer].answers_text;

                        break;
                    }
                    my_index_answer++;



                }

            }



            for (int i = 0; i < userAnswers.my.Length; i++)
            {
                Console.WriteLine($"your answer is {userAnswers.my[i]}");
                Console.WriteLine($"corrct answer is {m.text_ans[i]}");


            }


            Console.WriteLine($" youe grade is{grade}  from {m.array_question.Length} 🎉");
            END_time = DateTime.Now;

            Console.WriteLine($"time taken is{END_time - start_Time}");
        }
    }
} 
