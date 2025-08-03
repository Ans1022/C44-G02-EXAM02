namespace E_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Choose exam type (1 = Final, 2 = Practical): ");
            int examType = int.Parse(Console.ReadLine());

            Console.Write("Enter subject name: ");
            string subName = Console.ReadLine();

            Console.Write("Enter number of questions: ");
            int count = int.Parse(Console.ReadLine());

            Exam exam;
            if (examType == 1)
                exam = new FinalExam(60, count);
            else
                exam = new PracticalExam(60, count);

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nCreating Question #{i + 1}");
                Console.Write("Enter question header: ");
                string header = Console.ReadLine();

                Console.Write("Enter question body: ");
                string body = Console.ReadLine();

                Console.Write("Enter question mark: ");
                double mark = double.Parse(Console.ReadLine());

                Console.Write("Choose question type (1 = MCQ, 2 = True/False): ");
                int qType = int.Parse(Console.ReadLine());

                Question q;
                if (qType == 1)
                {
                    q = new MCQQuestion();
                    Console.Write("Enter number of choices: ");
                    int n = int.Parse(Console.ReadLine());

                    q.Answers = new Answer[n];
                    for (int j = 0; j < n; j++)
                    {
                        Console.Write($"Answer {j + 1} text: ");
                        q.Answers[j] = new Answer { Id = j + 1, Text = Console.ReadLine() };
                    }
                }
                else
                {
                    q = new TFQuestion();
                    Console.Write("Enter correct answer (1 = True, 2 = False): ");
                }

                q.Header = header;
                q.Body = body;
                q.Mark = mark;

                Console.Write("Enter correct answer Id: ");
                int correctId = int.Parse(Console.ReadLine());
                q.RightAnswer = q.Answers.FirstOrDefault(a => a.Id == correctId);

                exam.Questions[i] = q;
            }

            Subject subject = new Subject
            {
                SubjectId = 1,
                SubjectName = subName
            };

            subject.CreateExam(exam);
            subject.Show();
        }


    }
}
