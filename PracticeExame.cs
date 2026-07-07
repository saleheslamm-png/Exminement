using System;

namespace ExaminationSystem
{
    public class PracticeExam : Exam
    {
        public PracticeExam(int time, int numberOfQuestions)
            : base(time, numberOfQuestions)
        {

        }

        public override void ShowExam()
        {
            Console.WriteLine("===== Practice Exam =====");

            foreach (Question question in Questions)
            {
                question.Display();

                Console.Write("Your Answer : ");
                Console.ReadLine();

                if (question is TrueFalseQuestion tf)
                    Console.WriteLine("Correct Answer : " + tf.CorrectAnswer);

                else if (question is ChooseOneQuestion one)
                    Console.WriteLine("Correct Answer : " + one.CorrectAnswer);

                else if (question is MultipleChoiceQuestion multi)
                    Console.WriteLine("Correct Answer : " + multi.CorrectAnswer);

                Console.WriteLine();
            }

            Mode = ExamMode.Finished;
        }
    }
}
