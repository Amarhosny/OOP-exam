using OOP_Exam.Answers;
using OOP_Exam.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Exam
{
    internal class Final : Exam

    {
        private Mcq m;
        private True_False T;
        //private OOP_Exam.Answers.Answers Answers;
        private OOP_Exam.Answers.UserAnswers userAnswers;


        public Final()
        {

            // Time = int.Parse(Console.ReadLine());

            Numbers = 2; // make it two bec i have 2 queation only in fina; but each question has diffent number of question

            show_func();
            Console.WriteLine("ss");
            //showexam();
            Console.WriteLine("ss");
            userAnswers = new OOP_Exam.Answers.UserAnswers();

        }
        public override void show_func()
        {



            for (int i = 0; i < Numbers; i++)
            {

                int type;
                bool is_valid;
                bool is_valid2;
                int num_of_each;

                do
                {
                    Console.WriteLine("enter typeof Ques (1 for MCQ   2   for true_flase)");

                    is_valid = int.TryParse(Console.ReadLine(), out type);

                    Console.WriteLine("enter number of question of yout Type");


                    is_valid2 = int.TryParse(Console.ReadLine(), out num_of_each);



                }
                while ((!is_valid || !is_valid2) || (!(type <= 2) || !(num_of_each > 0 && num_of_each <= 20)));

                if (type == 1)
                {
                    m = new Mcq(num_of_each);
                }



                else
                {
                    T = new True_False(num_of_each);

                }

            }
        }

        public override void show_exam()


        {

            start_Time = DateTime.Now;
            Console.WriteLine("lets show");

            if (m != null)
                userAnswers.my = new string[m.array_question.Length];

            if (T != null)
                userAnswers.my_true_false = new string[T.array_question.Length];

            int index_choices = 0;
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
                Console.ForegroundColor = ConsoleColor.Green;

                bool is_valid;
                int answer_id;
                do
                {
                    Console.WriteLine("Chosee one correct answer");
                    is_valid = int.TryParse(Console.ReadLine(), out answer_id);
                }
                while (!(is_valid) || !(answer_id > 0 && answer_id <= 4));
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


            //==============================================================


            Console.WriteLine($" Question 2 T|F");

            my_index_answer = 0;
            int right_answer = 0;


            for (int l = 0; l < T.array_question.Length; l++)
            {

                for (int i = 0; i < 2; i++)
                {

                    Console.WriteLine(m.a[i]);


                }

                bool is_valid;
                int answer_id;
                do
                {
                    Console.WriteLine("Chosee one correct answer");
                    is_valid = int.TryParse(Console.ReadLine(), out answer_id);
                }
                while (!(is_valid) || !(answer_id > 0 && answer_id <= 4));

                if (T.right_answers[right_answer] == answer_id)
                {

                    grade++;


                }
                right_answer++;


                for (int k = 0; k < 4; k++)
                {
                    if (m.a[my_index_answer].COMPARE(answer_id))
                    {
                        userAnswers.my_true_false[l] = T.a[my_index_answer].answers_text;

                        break;
                    }
                    my_index_answer++;







                }
            }




            #region for showing my and coreect anser in mcq

            for (int i = 0; i < userAnswers.my.Length; i++)
            {
                Console.WriteLine($"your answer is {userAnswers.my[i]}");
                Console.WriteLine($"corrct answer is {m.text_ans[i]}");


            }

            #endregion
            #region n for showing my and coreect anser in T&f

            for (int i = 0; i < userAnswers.my_true_false.Length; i++)
            {
                Console.WriteLine($"your answer is {userAnswers.my_true_false[i]}");
                Console.WriteLine($"corrct answer is {T.text_ans[i]}");


            }


            #endregion

            Console.WriteLine($" youe grade is{grade}  from {T.array_question.Length + m.array_question.Length} 🎉");
            END_time = DateTime.Now;

            Console.WriteLine($"time taken is{END_time - start_Time}");



        }
    }
}
