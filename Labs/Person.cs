

namespace Labs
{
    /// <summary>
    /// Класс описывающий человека
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Имя
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Фамилия
        /// </summary>
        public string Surname { get; set; }

        /// <summary>
        /// Возраст
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// Пол
        /// </summary>
        public Gender Gender { get; set; }

        /// <summary>
        /// Создаёт человека
        /// </summary>
        /// <param name="name">Имя.</param>
        /// <param name="surname">Фамилия.</param>
        /// <param name="age">Возраст.</param>
        /// <param name="gender">Пол.</param>
        public Person(string name, string surname, int age, Gender gender)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Gender = gender;
        }

        /// <summary>
        /// Выводим информацию
        /// </summary>
        public void Print()
        {
            string genderText = Gender == Gender.Male ? "мужской" : "женский";
            System.Console.WriteLine(
                $"{Name} {Surname}, возраст: {Age}, пол: {genderText}");
        }
    }
}
