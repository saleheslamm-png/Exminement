using System;

namespace ExaminationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject("OOP");

            Console.WriteLine("Choose Exam Type");
            Console.WriteLine("1- Practice Exam");
            Console.WriteLine("2- Final Exam");

            int choice = int.Parse(Console.ReadLine());

            Exam exam;

            if (choice == 1)
                exam = new PracticeExam(60, 3);
            else
                exam = new FinalExam(60, 3);

            TrueFalseQuestion q1 = new TrueFalseQuestion(
                "True / False",
                "C# is Object Oriented ?",
                2,
                true);

            exam.Questions.Add(q1);

            ChooseOneQuestion q2 = new ChooseOneQuestion(
                "Choose One",
                "Capital Of Egypt ?",
                3,
                1);

            q2.Answers.Add(new Answer(1, "Cairo"));
            q2.Answers.Add(new Answer(2, "Alex"));
            q2.Answers.Add(new Answer(3, "Tanta"));
            q2.Answers.Add(new Answer(4, "Aswan"));

            exam.Questions.Add(q2);

            MultipleChoiceQuestion q3 = new MultipleChoiceQuestion(
                "Choose All",
                "Which are OOP Concepts ?",
                5,
                "1,2,4");

            q3.Answers.Add(new Answer(1, "Encapsulation"));
            q3.Answers.Add(new Answer(2, "Inheritance"));
            q3.Answers.Add(new Answer(3, "HTML"));
            q3.Answers.Add(new Answer(4, "Polymorphism"));

            exam.Questions.Add(q3);

            subject.Exam = exam;

            Student s1 = new Student("Islam");
            Student s2 = new Student("Ahmed");

            subject.ExamStarted += s1.Notify;
            subject.ExamStarted += s2.Notify;


            subject.StartExam();

            Console.WriteLine();
            Console.WriteLine("Exam Finished");

            Console.ReadKey();
        }
    }
}