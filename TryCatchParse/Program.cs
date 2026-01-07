while (true)
{
    try
    {
        Console.WriteLine("Please input a number:");
        int answerOne = int.Parse(Console.ReadLine());

        if (answerOne == 6)
            Console.WriteLine("I'm onto you...");

        Console.WriteLine("Please enter a second number:");
        int answerTwo = int.Parse(Console.ReadLine());

        if (answerOne == 6 && answerTwo == 7)
            Console.WriteLine("You got me....");

        break;
    }
    catch (FormatException)
    {
        Console.WriteLine("That wasn't a number. Try again.");
    }
}