// File: Player.cs
// Author: 	Mark Osborne
namespace beyondthehit;

internal class Player
{
    internal int spacex, spacey, lastSpacex, lastSpacey;
    internal int targetx;
    internal int targety;
    internal string playerChar = PlayerCharacter.PlayerRight; // initial facing
    internal List<Treatment> holding = [];
    internal int holdingCapacity = 1;
    internal int exhaustion;
    internal bool isSitting;

    internal Player? lastPlayer;

    internal Player()
    {
        // begin sitting on chair facing right
        spacex = ChairConstants.Chairx;
        spacey = ChairConstants.Chairy;
        targetx = spacex + 1;
        targety = spacey;
        lastSpacex = spacex;
        lastSpacey = spacey;
        exhaustion = 0;
    }

    internal void UpdateLast()
    {
        lastPlayer = (Player)MemberwiseClone();
    }

    
    internal string GetInformation(string spacer, bool turnOnly)
    {
        string information = "";
        if (holding.Count > 0)
        {
            Treatment treatment = holding[0];
            information += "Player Holding:" + Environment.NewLine +
                treatment.GetInformation("    ");
            information += Environment.NewLine;
        }

        information += $"Player Exhaustion:  {exhaustion}";

        information += GetChangeAmount(
            exhaustion,
            lastPlayer == null ? exhaustion : lastPlayer.exhaustion,
            lastPlayer == null);

        return information;
    }

    internal string GetChangeAmount(int thisAmount, int lastAmount, bool lastNull )
    {
        /* 
            Usage:
            
            information += GetChangeAmount(
            exhaustion,
            lastPlayer == null ? exhaustion : lastPlayer.exhaustion,
            lastPlayer == null);
         */

        string changeText = "";
        if (!lastNull)
        {
            changeText = " (no change)";
            int change = thisAmount - lastAmount;
            string changeSign = "";
            if (change > 0)
            {
                changeSign = "+";
            }
            if (change != 0)
            {
                changeText = $" ({changeSign}{change})";
            }
        }
        return changeText;
    }
}



