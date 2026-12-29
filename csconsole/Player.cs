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
        information += $"Player Exhaustion:  {exhaustion}";
        string exhaustionChangeText = "";
        if (lastPlayer != null)
        {
            // TODO Put into own helper function?
            exhaustionChangeText = " (no change)";
            int exhaustionChange = exhaustion - lastPlayer.exhaustion;
            if (exhaustionChange != 0)
            {
                exhaustionChangeText = $" ({exhaustionChange})";
            }
        }
        information += exhaustionChangeText + Environment.NewLine;
        if (holding.Count > 0)
        {
            Treatment treatment = holding[0];
            information += "Player Holding:     " + treatment.GetInformationShort("");
        }

        if (!turnOnly)
        {
            foreach (Treatment treatment in holding)
            {
                information += treatment.GetInformation(spacer + spacer);
            }
        }
        return information;
    }

}



