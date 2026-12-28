// File:    Program.cs
// Author: 	Mark Osborne
namespace beyondthehit;


internal static class Program
{

    static void Main()
    {
        // See https://aka.ms/new-console-template for more information
        Console.WriteLine("");
        Console.WriteLine("Beyond The Hit");
        Console.WriteLine("--------------");
        Console.WriteLine("");
        Console.WriteLine("In some country town, some kid is crossing the road...");
        Console.WriteLine("looking closely at his mobile phone.");
        Console.WriteLine("A truck hits him, but doesn't stop.");
        Console.WriteLine("He flies through the air, crashing through the front window of a small general practice.");
        Console.WriteLine("He lands on the operating table.");
        Console.WriteLine("He is really messed up.");
        Console.WriteLine("But the doctor is away and you are the housekeeper!");

        Console.WriteLine("");
        Console.WriteLine("You find the number for the regional hospital.");
        Console.WriteLine("They will send an air ambulance.");
        Console.WriteLine("But they can't get to you for 24 hours.");
        Console.WriteLine("Then the phone cut out. The internet won't work.");
        Console.WriteLine("");
        Console.WriteLine("You have to keep him alive until they arrive.");
        Console.WriteLine("You have to stabilise him in the first hour.");
        Console.WriteLine("You then have to keep him alive until the air ambulance arrives.");
        Console.WriteLine("Good luck! What happens beyond the hit is up to you.");
        Console.WriteLine("");
        Console.WriteLine("Hit Enter to begin.");
        Console.ReadLine();

        Game game = new();
        game.GameLoop();


    }
}


