using System;

namespace ExaminationSystem
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions)
            : base(time, numberOfQuestions)
        {

        }

        public override void ShowExam()
        {
            Console.WriteLine("===== Final Exam =====");

            foreach (Question question in Questions)
            {
                question.Display();

                Console.Write("Your Answer : ");
                Console.ReadLine();

                Console.WriteLine();
            }

            Mode = ExamMode.Finished;
        }
    }
}