using System;

namespace ExaminationSystem
{
    public class ChooseOneQuestion : Question
    {
        public int CorrectAnswer { get; set; }

        public ChooseOneQuestion(string header,
                                 string body,
                                 int mark,
                                 int correctAnswer)
            : base(header, body, mark)
        {
            CorrectAnswer = correctAnswer;
        }

        public override void Display()
        {
            Console.WriteLine(Header);
            Console.WriteLine(Body);

            foreach (Answer answer in Answers)
            {
                Console.WriteLine(answer);
            }
        }
    }
}
