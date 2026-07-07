using System;

namespace ExaminationSystem
{
    public class MultipleChoiceQuestion : Question
    {
        public string CorrectAnswer { get; set; }

        public MultipleChoiceQuestion(string header,
                                      string body,
                                      int mark,
                                      string correctAnswer)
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