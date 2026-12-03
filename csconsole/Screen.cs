// File: Screen.cs
// Author: 	Mark Osborne
namespace beyondthehit;


internal class Screen
{
	internal bool isProtoType;
	internal Game game;

	internal Screen(bool isProtoTyp, Game gam){
		isProtoType = isProtoTyp;
		game = gam;
	}

	internal void DrawScreen()
	{
		
		if (isProtoType == true) { // it knows true = 1
			Console.WriteLine("Prototype UI");
		}

		if (game.showHelp)
		{
			game.showHelp = false;
			ShowHelp();
		} else 
		{

			ShowInformation();
			DrawBoard();
		}
	}

	string GetSpaceDescription(int x, int y)
	{
		string desc = "";
		
		// check if chair
		if (this.game.chair.startx==x && this.game.chair.starty == y ){
			desc = this.game.chair.title;
		}
		

		// check if treatmentholder here
		foreach (TreatmentHolder treatmentHolder in game.treatmentHolders){
			if (treatmentHolder.startx == x && 
				treatmentHolder.starty == y && 
				treatmentHolder.isEmpty == false) {
				desc = desc + " - " + treatmentHolder.title ;
				foreach (Treatment treatment in treatmentHolder.holding)
				{
					desc = desc + Environment.NewLine +
					"  - " + treatment.treatmentType.description;
				}
			}
		}

		
		
		// check if bodypart here
		foreach (BodyPart bodyPart in game.patient.bodyParts)
		{
			if (bodyPart.startx == x && 
				bodyPart.starty==y) {
				desc = desc + " - " + bodyPart.space.description;
				foreach (Treatment treatment in bodyPart.holding)
				{
					desc = desc + Environment.NewLine +
					"  - " + treatment.treatmentType.description;
				}
			}
		}

		// check board space
		if (desc=="") desc = game.board.bspaces[x,y].description;
		return desc;
	}



	void DrawBoard()
	{

		string [,] dboard;
		

		dboard = new string [BoardConstants.boardWidth, BoardConstants.boardHeight];


		// draw board
		for (int y=0; y< BoardConstants.boardHeight; y++) {
			for (int x=0; x< BoardConstants.boardWidth; x++){
				BoardSpace boardspace = game.board.bspaces[x,y];
				dboard[x,y] = boardspace.character;
			}
		}

		// show body parts
		foreach (BodyPart bodyPart in game.patient.bodyParts)
		{
			dboard[bodyPart.startx,bodyPart.starty] =
				bodyPart.space.character;
			if (!game.showBoard)
			{
				foreach (Treatment treatment in bodyPart.holding)
				{
					dboard[bodyPart.startx,bodyPart.starty] = 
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
					dboard[treatmentHolder.startx,treatmentHolder.starty] = 
					treatment.treatmentType.character;
				}
				
			}
		}


		// show chair
		dboard[game.chair.startx,game.chair.starty] = game.chair.space.character;
					
		// place player char
		dboard [game.player.spacex,game.player.spacey] = game.player.playerChar;

		// place char player holding
		// only show if target space blank
		if (dboard[game.player.targetx,game.player.targety] == BoardConstants.tcblank)
		{
			foreach (Treatment treatment in game.player.holding)
			{
				dboard[game.player.targetx,game.player.targety] = 
			treatment.treatmentType.character;
			}
		}

		
		// draw board
		for (int y=0; y< BoardConstants.boardHeight; y++) {
			string line="";
			for (int x=0; x< BoardConstants.boardWidth; x++){
				line += dboard[x,y];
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
		Console.WriteLine("?            Show this help");
		Console.WriteLine("h            Show the board");
		Console.WriteLine("");
		Console.WriteLine("");

	}

	void ShowInformation()
	{
			// screen information
			Console.WriteLine("Player Position: "+game.player.spacex+","+
				game.player.spacey+" - "+GetSpaceDescription(game.player.spacex,game.player.spacey));
			Console.WriteLine("Player Facing: "+game.player.targetx+","+game.player.targety+
				" - "+GetSpaceDescription(game.player.targetx,game.player.targety));

			// game information
			Console.WriteLine(game.GetInformation());

			// patient information (includes bodyparts and their treatments)

			// player information (includes treatments)

			// treatment holder information (includes treatments)


		
	}
}


