using System;

namespace ExaminationSystem
{
    public abstract class Question
    {
        public string Header { get; set; }

        public string Body { get; set; }

        public int Mark { get; set; }

        public AnswerList Answers { get; set; }

        public Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
            Answers = new AnswerList();
        }

        public abstract void Display();
    }
}