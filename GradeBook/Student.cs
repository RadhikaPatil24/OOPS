using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Grade
{
    internal class Student
    {
        private int rollNumber;
        private string name;
        private Dictionary<string, int> marks;



        public string Name { get; set; }
        public int RollNo { get; set; }
        public Dictionary<string, int> Marks { get; set; }

        public Student(int rollNo, string name)
        {
           RollNo = rollNo;
             Name= name;
            Marks = new Dictionary<string, int>();
        }
      
        public double GetAverage()
        {
            if (Marks.Count == 0)
                return 0;

            int total = 0;
            foreach (var score in Marks.Values)
            {
                total += score;
            }
            return total / (double)Marks.Count;
        }
    }
}
//public void AddMark(string subject, int mark)
//{
//    if (mark >= 0 && mark <= 100)
//    {
//        marks[subject] = mark;
//    }
//    else
//    {
//        Console.WriteLine($"Invalid mark for {subject}: {mark}. Marks should be between 0 and 100.");
//    }
//}