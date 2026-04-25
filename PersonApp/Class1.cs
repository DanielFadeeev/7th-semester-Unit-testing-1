using System;

namespace PersonApp
{
    public class Person
    {
        public string LastName;     
        public string FirstName;
        public string Patronymic;
        public DateTime BirthDate;  
        public string Gender;
        public double Height;       
        public double Weight;       

        public Person(string lastName, string firstName, string patronymic, DateTime birthDate, string gender, double height, double weight)
        {
            LastName = lastName;
            FirstName = firstName;
            Patronymic = patronymic;
            BirthDate = birthDate;
            Gender = gender;
            Height = height;
            Weight = weight;
        }

        public string GetShortName()
        {
            if (string.IsNullOrEmpty(Patronymic))
            {
                return $"{LastName} {FirstName[0]}.";
            }
            return $"{LastName} {FirstName[0]}.{Patronymic[0]}.";
        }

        public double GetBMI()
        {
            if (Height <= 0) return 0; 
            double res = Weight / (Height * Height);
            return Math.Round(res, 2); 
        }

        public string GetStatus()
        {
            int age = DateTime.Today.Year - BirthDate.Year;

            if (DateTime.Today.Month < BirthDate.Month || (DateTime.Today.Month == BirthDate.Month && DateTime.Today.Day < BirthDate.Day))
            {
                age--;
            }

            if (age <= 13) return "ребенок";
            if (age >= 14 && age < 18) return "подросток"; // ВОТ ТУТ ИСПРАВИЛ! БЫЛО <=, СТАЛО <
            return "совершеннолетний";
        }

        public override string ToString()
        {
            return $"Человек: {GetShortName()}, Статус: {GetStatus()}";
        }
    }
}