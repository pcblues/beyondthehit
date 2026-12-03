// File:    Program.cs
// Author: 	Mark Osborne
namespace beyondthehit;


internal class Program 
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
        Console.WriteLine("He flies through the air, crashing through the front window of your small general practice.");
        Console.WriteLine("He lands on your operating table.");
        Console.WriteLine("He is really messed up.");
        Console.WriteLine("");
        Console.WriteLine("You call the regional hospital to get an air ambulance.");
        Console.WriteLine("They can't get to you for 24 hours.");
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


