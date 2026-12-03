
namespace Labs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person1 = new Person("Иван", "Петров", 30, Gender.Male);
            Person person2 = new Person("Анна", "Смирнова", 25, Gender.Female);


            string genderText1 = person1.Gender == Gender.Male ? "мужской" : "женский";
            string genderText2 = person2.Gender == Gender.Male ? "мужской" : "женский";
            System.Console.WriteLine(
                $"{person1.Name} {person1.Surname}, возраст: {person1.Age}, пол: {genderText1}");
            System.Console.WriteLine(
                $"{person2.Name} {person2.Surname}, возраст: {person2.Age}, пол: {genderText2}");



            // Иначе консоль закрывается до того как пользователь ее прочитает
            System.Console.ReadKey();

        }
    }
}
