# Beyond the Hit (Game)

"In a quiet country town, a distracted teenager is hit by a truck while crossing the road.\
The teenager flies through the window and lands on the local doctor's operating table.\
The doctor is away, and you are his housekeeper!
You have to keep this poor victim alive until the air ambulance arrives..."

## Approach

I'm building a game from scratch in C# for fun and learning.

Since it is easy to get bogged down in any of the aspects of the game's  development, it is important for me to stick to a plan and grow the game in a logical manner.

1. Design the game "on paper"

    - The design of a game is where most of the thinking and decision-making occurs.

2. Create a simple UI to show the game "board" and stats
    - I built a simple text version of the UI.
    - I didn't want to change the game mechanics to suit the visual representation, or the game might suck. Good mechanics make games fun.
3. Refactor constants
    - I initially started the project in C#, but moved it to AppGameKit Studio (the agk folder) because I thought I would learn the game engine while I wrote the game.
    - AGK Studio lets you use their BASIC-like scripting language, or C++. I chose the scripting language in order to make progress rather than learn C++ as well.
    - This meant all the constants had simple types and had to be grouped using naming conventions in a single namespace (Oof!)
    - Having to learn how to use a new graphic engine just to print out debug info and a simple version of the game screen made me realise the game should be working before I worry about the UI.
    - So we are back in C# where I refactored the constants into their own enum and static class types as required.
4. Implement the mechanics
5. Refactor the working game
    - YOU ARE HERE
    - So do you write tests or perform them with a pen and paper
    - I am moving code around to make it better. 
    - Probably a good idea before upgrading the graphics, etc.
    - I want sensible and organised game code to plug into a game engine.
6. Make graphics, sound and music
    - C# lets me use Godot. We'll see.


## Playing Instructions
- Press ? to get onscreen help
- The bench has all the available treatments at the start of a level
- Move into the bench to cycle the contents
- Space to pick up and put down treatments
- When a player performs an action with a treatment, game objects have their stats recalculated


