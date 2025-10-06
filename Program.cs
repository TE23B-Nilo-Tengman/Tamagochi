
Console.WriteLine("Vad heter Tamagochin?");
Tamagochi t = new()
{
    name = Console.ReadLine()
};

while (t.GetAlive() == true)
{
    t.Tick();
    t.PrintStats();

    Console.WriteLine("");
    Console.WriteLine("");


    Console.WriteLine("fan vill du?");
    Console.WriteLine("Teach | Feed | Hi | Inget(allt annat)");
    string choice = Console.ReadLine();
    if (choice == "Teach")
    {
        Console.WriteLine("vad ska jäveln lära sig?");
        t.Teach(Console.ReadLine());
    }
    else if (choice == "Feed")
    {
        t.Feed();
    }
    else if (choice == "Hi")
    {
        t.Hi();
    }
    else
    {
        //inget
    }

    Console.WriteLine("");
    Console.WriteLine("");

}









Console.ReadLine();