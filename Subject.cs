using System;

namespace ExaminationSystem
{
    public delegate void ExamStartedHandler();

    public class Subject
    {
        public string Name { get; set; }

        public Exam Exam { get; set; }

        public event ExamStartedHandler ExamStarted;

        public Subject(string name)
        {
            Name = name;
        }

        public void StartExam()
        {
            Console.WriteLine($"Subject : {Name}");

            ExamStarted?.Invoke();

            Console.WriteLine();

            Exam.Mode = ExamMode.Starting;

            Exam.ShowExam();
        }
    }
}