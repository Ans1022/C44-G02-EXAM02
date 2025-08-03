using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_OOP
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            Console.WriteLine("=== Practical Exam ===");
            foreach (var q in Questions)
            {
                q.Display();
                Console.WriteLine($"Correct Answer: {q.RightAnswer}\n");
            }
        }
    }
}
