using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_OOP
{
    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public double Mark { get; set; }
        public Answer[] Answers { get; set; }
        public Answer RightAnswer { get; set; }

        public virtual void Display()
        {
            Console.WriteLine($"Q: {Header} - {Body} (Mark: {Mark})");
            foreach (var ans in Answers)
            {
                Console.WriteLine(ans);
            }
        }
    }
}
