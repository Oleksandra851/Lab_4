using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;

namespace StudentApp
{
    public enum Education { Master, Bachelor, SecondEducation }

    public class Person : IComparable, IComparer<Person>
    {
        protected string _firstName;
        protected string _lastName;
        protected DateTime _birthDate;

        public Person(string firstName, string lastName, DateTime birthDate)
        {
            _firstName = firstName;
            _lastName = lastName;
            _birthDate = birthDate;
        }

        public Person() : this("Unknown", "Unknown", DateTime.Now) { }

        public string FirstName { get => _firstName; init => _firstName = value; }
        public string LastName { get => _lastName; init => _lastName = value; }
        public DateTime BirthDate { get => _birthDate; init => _birthDate = value; }

        public int CompareTo(object? obj)
        {
            if (obj is Person other)
            {
                int lastCmp = _lastName.CompareTo(other._lastName);
                if (lastCmp != 0) return lastCmp;
                int firstCmp = _firstName.CompareTo(other._firstName);
                if (firstCmp != 0) return firstCmp;
                return _birthDate.CompareTo(other._birthDate);
            }
            throw new ArgumentException("Object is not a Person");
        }

        public int Compare(Person? x, Person? y)
        {
            if (x == null || y == null) return 0;
            return x.BirthDate.CompareTo(y.BirthDate);
        }

        public override bool Equals(object? obj)
        {
            if (obj is Person p) return _firstName == p._firstName && _lastName == p._lastName && _birthDate == p._birthDate;
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(_firstName, _lastName, _birthDate);
        public override string ToString() => $"{_firstName} {_lastName}";
    }

    public class Student : Person
    {
        private Education _degree;
        private int _group;

        public Student(Person p, Education d, int g) : base(p.FirstName, p.LastName, p.BirthDate)
        {
            _degree = d;
            _group = g;
        }

        public Person BasePerson => new Person(_firstName, _lastName, _birthDate);
    }

    public class PerformanceTester
    {
        private List<Person> _standardList = new();
        private Dictionary<Person, Student> _standardDict = new();
        private ImmutableList<Person> _immutableList;
        private ImmutableDictionary<Person, Student> _immutableDict;
        private SortedList<Person, Student> _sortedList = new();
        private SortedDictionary<Person, Student> _sortedDict = new();

        public PerformanceTester(int count)
        {
            Console.WriteLine($"\nГенерація колекцій на {count} елементів...");
            var tempPersonList = new List<Person>(count);
            var tempDict = new Dictionary<Person, Student>(count);

            for (int i = 0; i < count; i++)
            {
                var p = new Person($"Name{i}", $"Surname{i}", DateTime.Now.AddDays(i));
                var s = new Student(p, Education.Bachelor, 100 + i);

                tempPersonList.Add(p);
                tempDict.Add(p, s);
                _standardList.Add(p);
                _standardDict.Add(p, s);
                _sortedList.Add(p, s);
                _sortedDict.Add(p, s);
            }

            _immutableList = tempPersonList.ToImmutableList();
            _immutableDict = tempDict.ToImmutableDictionary();
            Console.WriteLine("Генерацію завершено.\n");
        }

        public void RunTests()
        {
            if (_standardList.Count == 0) return;

            var firstPerson = _standardList[0];
            var middlePerson = _standardList[_standardList.Count / 2];
            var lastPerson = _standardList[_standardList.Count - 1];
            var missingPerson = new Person("None", "None", DateTime.MinValue);

            Person[] searchKeys = { firstPerson, middlePerson, lastPerson, missingPerson };
            string[] labels = { "Перший елемент", "Центральний елемент", "Останній елемент", "Неіснуючий елемент" };

            for (int i = 0; i < 4; i++)
            {
                var target = searchKeys[i];
                Console.WriteLine($"=== Пошук: {labels[i]} ===");
                Measure("Standard List", () => _standardList.Contains(target));
                Measure("Immutable List", () => _immutableList.Contains(target));
                Console.WriteLine("-");
                Measure("Standard Dictionary", () => _standardDict.ContainsKey(target));
                Measure("Immutable Dictionary", () => _immutableDict.ContainsKey(target));
                Console.WriteLine("-");
                Measure("Sorted List (Key)", () => _sortedList.ContainsKey(target));
                Measure("Sorted Dictionary (Key)", () => _sortedDict.ContainsKey(target));
                Console.WriteLine();
            }
        }

        public void DemonstrateImmutableMutation()
        {
            Console.WriteLine("=== Демонстрація логіки ImmutableList ===");
            var studentToAdd = new Person("New", "Student", DateTime.Now);

            var oldReference = _immutableList;
            _immutableList = _immutableList.Add(studentToAdd);

            Console.WriteLine($"Попередня версія списку: {oldReference.Count} елементів");
            Console.WriteLine($"Нова версія списку (після Add): {_immutableList.Count} елементів");
            Console.WriteLine($"Об'єкти в пам'яті різні? {!ReferenceEquals(oldReference, _immutableList)} (Підтверджує Immutable логіку)");
            Console.WriteLine();
        }

        private void Measure(string collectionName, Action action)
        {
            action();
            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < 1000; i++)
            {
                action();
            }
            sw.Stop();
            Console.WriteLine($"{collectionName,-25}: {sw.ElapsedTicks} ticks");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №4: Дослідження продуктивності колекцій");

            int n = 0;
            while (true)
            {
                Console.Write("\nВведіть кількість елементів для формування колекцій (рекомендовано 50000 - 100000): ");
                if (int.TryParse(Console.ReadLine(), out n) && n > 0)
                {
                    break;
                }
                Console.WriteLine("Помилка! Будь ласка, введіть коректне ціле число більше нуля.");
            }

            PerformanceTester tester = new PerformanceTester(n);

            tester.DemonstrateImmutableMutation();
            tester.RunTests();

            Console.WriteLine("\nТестування завершено.");
            Console.ReadKey();
        }
    }
}
