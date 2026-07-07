using System;

namespace ExaminationSystem
{
    public class Student
    {
        public string Name { get; set; }

        public Student(string name)
        {
            Name = name;
        }

        public void Notify()
        {
            Console.WriteLine($"{Name} : Exam Started");
        }
    }
}