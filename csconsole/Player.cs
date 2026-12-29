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

        information+= $"Player Exhaustion:  {exhaustion}";
        string exhaustionChangeText = "";
        if (lastPlayer != null)
        {
            // TODO Put into own helper function?
            exhaustionChangeText = " (no change)";
            int exhaustionChange = exhaustion - lastPlayer.exhaustion;
            string exhaustionChangeSign = "";
            if (exhaustionChange > 0)
            {
                exhaustionChangeSign = "+";
            }
            if (exhaustionChange != 0)
            {
                exhaustionChangeText = $" ({exhaustionChangeSign}{exhaustionChange})";
            }
        }
        information += exhaustionChangeText;

        return information;
    }

}



