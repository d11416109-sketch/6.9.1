using System.Security.Cryptography.X509Certificates;

namespace _6._9._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p1;

            string str = Console.ReadLine();

            if ( str == "1")
            {
                p1 = new Student();
            }
            else
            {
                p1 = new Teacher();
            }

            Console.WriteLine(p1.GetName());
        }
    }
}
