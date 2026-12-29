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

    internal string GetInformation(string spacer)
    {
        string information = "";
        information += "(" + playerChar + ")" + Environment.NewLine;
        information += "[Other Player Information]" + Environment.NewLine;
        foreach (Treatment treatment in holding)
        {
            information += treatment.GetInformation(spacer + spacer);
        }
        return information;
    }

}



