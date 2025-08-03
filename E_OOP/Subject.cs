using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_OOP
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam Exam { get; set; }

        public void CreateExam(Exam exam)
        {
            Exam = exam;
        }

        public void Show()
        {
            Console.WriteLine($"Subject: {SubjectName}");
            Exam.ShowExam();
        }
    }
}
