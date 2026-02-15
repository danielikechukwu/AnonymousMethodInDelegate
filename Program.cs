namespace AnonymousMethodInDelegate
{
    class Program
    {        

        static void Main(string[] args)
        {

            GreetingsDelegate gd = delegate (string name)
            {
                return "Hello @" + name + " Welcome to Dotnet Tutorials";
            };

            string GreetingsMessage = gd.Invoke("Daniel Ikechukwu");

            Console.WriteLine(GreetingsMessage);
        }
    }

    public delegate string GreetingsDelegate(string name);
}