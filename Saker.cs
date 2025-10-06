class Tamagochi
{
    private int hunger = 0;
    private int boredom = 0;
    private List<string> words = [];
    private bool isAlive = true;
    public string name;

    public void Tick()
    {
        hunger += 2;
        boredom += 2;
        if (hunger >= 10 || boredom >= 10)
        {
            isAlive = false;
        }
    }
    public bool GetAlive()
    {
        if (isAlive == true)
        {
            return true;

        }
        else
        {
            return false;
        }
    }
    public void Feed()
    {
        hunger -= 5;
    }
    private void ReduceBoredom()
    {
        boredom -= 5;
    }
    public void PrintStats()
    {
        Console.WriteLine($"{name},s stats:");
        Console.WriteLine($"hunger = {hunger}");
        Console.WriteLine($"boredom = {boredom}");
        Console.WriteLine($"is alive = {isAlive}");
    }
    public void Teach(string tWord)
    {
        words.Add(tWord);
        ReduceBoredom();
    }
    public void Hi()
    {
        Console.WriteLine(words[Random.Shared.Next(0, words.Count)]);
        ReduceBoredom();
    }
}



