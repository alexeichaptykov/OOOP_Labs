
namespace Labs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person1 = new Person("Иван", "Петров", 30, Gender.Male);
            Person person2 = new Person("Анна", "Смирнова", 25, Gender.Female);

            person1.Print();
            person2.Print();

            System.Console.ReadKey();
        }
    }
}
