using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PersonApp; 

namespace UnitTestProject1
{
    [TestClass]
    public class UnitTest1
    {
        // ================= 1. ТЕСТЫ ФИО (GetShortName) =================
        [TestMethod]
        public void GetShortName_FullData_IvanovIIreturned()
        {
            Person p = new Person("Иванов", "Иван", "Иванович", new DateTime(2000, 1, 1), "М", 1.8, 80);
            Assert.AreEqual("Иванов И.И.", p.GetShortName());
        }

        [TestMethod]
        public void GetShortName_NoPatronymic_PetrovPreturned()
        {
            Person p = new Person("Петров", "Петр", "", new DateTime(2000, 1, 1), "М", 1.8, 70);
            Assert.AreEqual("Петров П.", p.GetShortName());
        }

        [TestMethod]
        public void GetShortName_Woman_AnnaAreturned()
        {
            Person p = new Person("Белых", "Анна", "Сергеевна", new DateTime(2000, 1, 1), "Ж", 1.6, 50);
            Assert.AreEqual("Белых А.С.", p.GetShortName());
        }

        [TestMethod]
        public void GetShortName_ShortLastName_LiLreturned()
        {
            Person p = new Person("Ли", "Лев", "Янович", new DateTime(2000, 1, 1), "М", 1.7, 60);
            Assert.AreEqual("Ли Л.Я.", p.GetShortName());
        }

        [TestMethod]
        public void GetShortName_EmptyStrings_ErrorReturned()
        {
            Person p = new Person("Смирнов", "Олег", null, new DateTime(2000, 1, 1), "М", 1.8, 80);
            Assert.AreEqual("Смирнов О.", p.GetShortName());
        }

        // ================= 2. ТЕСТЫ ИМТ (GetBMI) =================
        [TestMethod]
        public void GetBMI_Normal_24_69returned()
        {
            Person p = new Person("А", "Б", "В", new DateTime(2000, 1, 1), "М", 1.80, 80);
            Assert.AreEqual(24.69, p.GetBMI());
        }

        [TestMethod]
        public void GetBMI_Small_18_59returned()
        {
            Person p = new Person("А", "Б", "В", new DateTime(2000, 1, 1), "М", 1.64, 50);
            Assert.AreEqual(18.59, p.GetBMI());
        }

        [TestMethod]
        public void GetBMI_ZeroHeight_0returned()
        {
            Person p = new Person("А", "Б", "В", new DateTime(2000, 1, 1), "М", 0, 70);
            Assert.AreEqual(0, p.GetBMI());
        }

        [TestMethod]
        public void GetBMI_HighWeight_30_86returned()
        {
            Person p = new Person("А", "Б", "В", new DateTime(2000, 1, 1), "М", 1.8, 100);
            Assert.AreEqual(30.86, p.GetBMI());
        }

        [TestMethod]
        public void GetBMI_Negative_0returned()
        {
            Person p = new Person("А", "Б", "В", new DateTime(2000, 1, 1), "М", -1.5, 60);
            Assert.AreEqual(0, p.GetBMI());
        }

        // ================= 3. ТЕСТЫ СТАТУСА (GetStatus) =================
        [TestMethod]
        public void GetStatus_Child8_ChildReturned()
        {
            Person p = new Person("А", "Б", "В", DateTime.Today.AddYears(-8), "М", 1.3, 30);
            Assert.AreEqual("ребенок", p.GetStatus());
        }

        [TestMethod]
        public void GetStatus_Child13_ChildReturned()
        {
            Person p = new Person("А", "Б", "В", DateTime.Today.AddYears(-13), "М", 1.5, 40);
            Assert.AreEqual("ребенок", p.GetStatus());
        }

        [TestMethod]
        public void GetStatus_Teen15_TeenagerReturned()
        {
            Person p = new Person("А", "Б", "В", DateTime.Today.AddYears(-15), "М", 1.7, 60);
            Assert.AreEqual("подросток", p.GetStatus());
        }

        [TestMethod]
        public void GetStatus_Adult18_AdultReturned()
        {
            Person p = new Person("А", "Б", "В", DateTime.Today.AddYears(-18), "М", 1.8, 70);
            Assert.AreEqual("совершеннолетний", p.GetStatus());
        }

        [TestMethod]
        public void GetStatus_Old40_AdultReturned()
        {
            Person p = new Person("А", "Б", "В", DateTime.Today.AddYears(-40), "М", 1.8, 90);
            Assert.AreEqual("совершеннолетний", p.GetStatus());
        }

        // ================= 4. ТЕСТЫ ВЫВОДА (ToString) =================
        [TestMethod]
        public void ToString_AdultMan_CorrectStringReturned()
        {
            Person p = new Person("Иванов", "Иван", "Иванович", DateTime.Today.AddYears(-20), "М", 1.8, 80);
            Assert.AreEqual("Человек: Иванов И.И., Статус: совершеннолетний", p.ToString());
        }

        [TestMethod]
        public void ToString_ChildNoPatronymic_CorrectStringReturned()
        {
            Person p = new Person("Петров", "Петр", "", DateTime.Today.AddYears(-10), "М", 1.4, 35);
            Assert.AreEqual("Человек: Петров П., Статус: ребенок", p.ToString());
        }

        [TestMethod]
        public void ToString_TeenGirl_CorrectStringReturned()
        {
            Person p = new Person("Иванова", "Анна", "Сергеевна", DateTime.Today.AddYears(-15), "Ж", 1.6, 50);
            Assert.AreEqual("Человек: Иванова А.С., Статус: подросток", p.ToString());
        }

        [TestMethod]
        public void ToString_AdultNullPatronymic_CorrectStringReturned()
        {
            Person p = new Person("Сидоров", "Олег", null, DateTime.Today.AddYears(-30), "М", 1.7, 70);
            Assert.AreEqual("Человек: Сидоров О., Статус: совершеннолетний", p.ToString());
        }

        [TestMethod]
        public void ToString_JustBorn_CorrectStringReturned()
        {
            Person p = new Person("Новиков", "Николай", "Николаевич", DateTime.Today, "М", 0.5, 3);
            Assert.AreEqual("Человек: Новиков Н.Н., Статус: ребенок", p.ToString());
        }
    }
}
