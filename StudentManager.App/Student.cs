using System;

namespace StudentManager.App
{
    public class Student
    {
        private double _grade;

        public string Name { get; set; }
        public int Age { get; set; }
        public string Major { get; set; }

        public double Grade
        {
            get => _grade;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException(nameof(Grade), "Grade must be between 0 and 100.");
                _grade = value;
            }
        }

        public Student(string name, int age, string major, double grade)
        {
            Name = name;
            Age = age;
            Major = major;
            Grade = grade;
        }

        public string GetLetter()
        {
            if (Grade >= 90) return "A";
            if (Grade >= 80) return "B";
            if (Grade >= 70) return "C";
            if (Grade >= 60) return "D";
            return "F";
        }
    }
}
