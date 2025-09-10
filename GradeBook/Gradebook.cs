using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grade
{
    internal class Gradebook
    {
        private List<Student> students;
        public Gradebook()
        {
            students = new List<Student>(); 
        }
        public void AddStudent(Student student)
        {
            students.Add(student);
        }
        public void PrintRankings()
        {
            // Bubble sort by average descending
            for (int i = 0; i < students.Count - 1; i++)
            {
                for (int j = 0; j < students.Count - i - 1; j++)
                {
                    if (students[j].GetAverage() < students[j + 1].GetAverage())
                    {
                        // swap
                        Student temp = students[j];
                        students[j] = students[j + 1];
                        students[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("\nRankings:");
            int rank = 1;
            foreach (var student in students)
            {
                Console.WriteLine($"{rank}. {student.Name} - Average: {student.GetAverage()}");
                rank++;
            }
        }
    }
}
