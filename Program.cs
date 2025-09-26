namespace Topic_7._2___Assignments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-- Assignment 1 --");
            Console.WriteLine();

            for (int i = 10; i >= 0; i = i - 1)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine();
            Console.WriteLine("Blast off!");

            Console.WriteLine();
            Console.WriteLine("-- Assignment 2 --");
            Console.WriteLine();

            Console.WriteLine("  X \t Y");
            Console.WriteLine("------------");

            for (int i = -10; i <= 10; i = i + 2)
            {
                int y = (i * i);

                Console.WriteLine(" " + i + "\t" + y);
            }

            Console.WriteLine();
            Console.WriteLine("-- Assignment 3 --");
            Console.WriteLine();

            int repeat = 10;

            Console.Write("Enter your name: ");
            string userName = Console.ReadLine();

            Console.WriteLine();

            if (userName == "Aldworth")
            {
                repeat = 5;
            }
            
            for (int i = 1; i <= repeat; i = i + 1)
                {
                    Console.WriteLine(userName);
                }
        }    
    }
}
