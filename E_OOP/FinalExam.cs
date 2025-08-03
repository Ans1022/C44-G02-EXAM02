using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_OOP
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine("=== Final Exam ===");
            double totalGrade = 0;
            foreach (var q in Questions)
            {
                q.Display();
                totalGrade += q.Mark;
                Console.WriteLine();
            }
            Console.WriteLine($"Total Grade: {totalGrade}");
        }
    }
}
