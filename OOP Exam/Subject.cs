using OOP_Exam.Exam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    internal class Subject
    {
        public int subject_id { get; }

        public string subject_name { get; set; }

        public OOP_Exam.Exam.Exam exam;


        public Subject(int Subject_id, string subject_name) : this()
        {

            this.subject_id = Subject_id;
            this.subject_name = subject_name;



        }
        public Subject()
        {


            Console.WriteLine("plesr enter type of exame(1 for final |  2 for  practical) ");


            functionalites();

        }


        public void functionalites()
        {


            int type = int.Parse(Console.ReadLine());

            switch (type)
            {
                case 1:
                    {
                        this.exam = new Final();
                    }
                    break;


                case 2:
                    {
                        this.exam = new Practical();
                    }
                    break;


                default:
                    {
                        Console.WriteLine("not valid");
                    }
                    break;

            }




        }
    }
}
