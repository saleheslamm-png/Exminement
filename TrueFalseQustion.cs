
using System;

namespace ExaminationSystem
{
    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public TrueFalseQuestion(string header,
                                 string body,
                                 int mark,
                                 bool correctAnswer)
            : base(header, body, mark)
        {
            CorrectAnswer = correctAnswer;

            Answers.Add(new Answer(1, "True"));
            Answers.Add(new Answer(2, "False"));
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