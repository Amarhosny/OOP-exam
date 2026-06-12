using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam.Exam
{
    internal  abstract class Exam
    {
        public DateTime start_Time { get; set; }
        public DateTime END_time { get; set; }
        public int Numbers { get; set; }


        public abstract void show_func();
        public abstract void show_exam();
    }
}
