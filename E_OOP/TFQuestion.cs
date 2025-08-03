using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_OOP
{
    public class TFQuestion : Question
    {
        public TFQuestion()
        {
            Answers = new Answer[]
            {
            new Answer { Id = 1, Text = "True" },
            new Answer { Id = 2, Text = "False" }
            };
        }
    }
}
