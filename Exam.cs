using System;

namespace ExaminationSystem
{
    public abstract class Exam
    {
        public int Time { get; set; }

        public int NumberOfQuestions { get; set; }

        public ExamMode Mode { get; set; }

        public QuestionList Questions { get; set; }

        public Subject Subject { get; set; }

        public Exam(int time, int numberOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = new QuestionList();
            Mode = ExamMode.Queued;
        }

        public abstract void ShowExam();
    }
}