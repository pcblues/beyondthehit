// File: Screen.cs
// Author: 	Mark Osborne
namespace beyondthehit;


internal class Screen
{
    internal bool isProtoType;
    internal Game game;

    internal Screen(bool isProtoTyp, Game gam)
    {
        isProtoType = isProtoTyp;
        game = gam;
    }

    internal void DrawScreen()
    {

        if (isProtoType)
        { // it knows true = 1
          //Console.WriteLine("Prototype UI");
        }

        if (game.showHelp)
        {
            game.showHelp = false;
            ShowHelp();
        }
        else
        {
            DrawBoard();
        }
    }



    void DrawBoard()
    {

        string[,] dboard;


        dboard = new string[BoardConstants.Width, BoardConstants.Height];


        // draw board
        for (int y = 0; y < BoardConstants.Height; y++)
        {
            for (int x = 0; x < BoardConstants.Width; x++)
            {
                BoardSpace boardspace = game.board.bspaces[x, y];
                dboard[x, y] = boardspace.character;
            }
        }

        // show body parts
        foreach (BodyPart bodyPart in game.patient.bodyParts)
        {
            dboard[bodyPart.startx, bodyPart.starty] =
                bodyPart.space.character;
            if (!game.showBoard)
            {
                foreach (Treatment treatment in bodyPart.holding)
                {
                    dboard[bodyPart.startx, bodyPart.starty] =
                    treatment.treatmentType.character;
                }

            }
        }

        // show treatmentholders
        foreach (TreatmentHolder treatmentHolder in game.treatmentHolders)
        {
            dboard[treatmentHolder.startx, treatmentHolder.starty] = treatmentHolder.space.character;
            if (!game.showBoard)
            {
                foreach (Treatment treatment in treatmentHolder.holding)
                {
                    dboard[treatmentHolder.startx, treatmentHolder.starty] =
                    treatment.treatmentType.character;
                }

            }
        }

        // show chair
        dboard[game.chair.startx, game.chair.starty] = game.chair.space.character;

        // place player char
        dboard[game.player.spacex, game.player.spacey] = game.player.playerChar;

        // place char player holding
        // only show if target space blank
        if (dboard[game.player.targetx, game.player.targety] == BoardCharacter.Blank)
        {
            foreach (Treatment treatment in game.player.holding)
            {
                dboard[game.player.targetx, game.player.targety] =
            treatment.treatmentType.character;
            }
        }

        ShowInformation();

        // show important turn information
        Console.WriteLine(game.GetTurnInfo());

        // draw board
        for (int y = 0; y < BoardConstants.Height; y++)
        {
            string line = "";
            for (int x = 0; x < BoardConstants.Width; x++)
            {
                line += dboard[x, y];
            }
            Console.WriteLine(line);
        }

        // reset game flags that affect display
        game.showBoard = false;
    }

    void ShowHelp()
    {
        Console.WriteLine("");
        Console.WriteLine("QUICK HELP");
        Console.WriteLine("");
        Console.WriteLine("asdw/Arrows  Move player");
        Console.WriteLine("Space/Enter  Player action");
        Console.WriteLine("z            Wait (counts as a turn)");
        Console.WriteLine("q            Quit (suddenly)");
        Console.WriteLine("?            Show this help");
        Console.WriteLine("l            Show the symbols and their meanings");
        Console.WriteLine("h            Show the board without items");
        Console.WriteLine("`            Show all information");
        Console.WriteLine("1            Show Game information");
        Console.WriteLine("2            Show Player information");
        Console.WriteLine("3            Show Patient information");
        Console.WriteLine("4            Show Left Arm information");
        Console.WriteLine("5            Show Right Arm information");
        Console.WriteLine("6            Show Left Leg information");
        Console.WriteLine("7            Show Right Leg information");
        Console.WriteLine("8            Show Stomach information");
        Console.WriteLine("9            Show Heart information");
        Console.WriteLine("0            Show Treatment Holder information");
        Console.WriteLine("");

    }

    void ShowInformation()
    {

        // game information
        Console.WriteLine(game.GetInformation());

    }

}


