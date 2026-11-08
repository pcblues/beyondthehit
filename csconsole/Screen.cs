// File: Screen.cs
// Author: 	Mark Osborne
using System;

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

		
		//Console.WriteLine( "FPS: "+Str(ScreenFPS()) )
		//Console.WriteLine( "Update Time: "+Str(GetUpdateTime()))
		Console.WriteLine("Player Position: "+game.player.spacex+","+
			game.player.spacey+" - "+GetSpaceDescription(game.player.spacex,game.player.spacey));
		Console.WriteLine("Player Facing: "+game.player.targetx+","+game.player.targety+
			" - "+GetSpaceDescription(game.player.targetx,game.player.targety));
		Console.WriteLine("Debug Message: "+game.debugMsg);
		Console.WriteLine("Time elapsed: "+ game.timeElapsed);
		Console.WriteLine("Current Level: "+game.currentLevel.ToString());
		Console.WriteLine("Start Time: "+game.startTime.ToString());
		Console.WriteLine("Show Hints: "+game.showHints.ToString());
		DrawBoard();

	}

	string GetSpaceDescription(int x, int y)
	{
		string desc = "";
		
		// check if chair
		if (this.game.chair.startx==x && this.game.chair.starty == y ){
			desc = desc + " - " + this.game.chair.title;
		}
		
		// check if treatment here
		for (int z=0; z<TreatmentConstants.treatmentCount;z++) {
			if (this.game.treatments[z].x == x && this.game.treatments[z].y==y ) {
				desc = desc + " - " + this.game.treatments[z].treatmentType.title ;
			}
		}

		// check if treatmentholder here
		for (int z=0; z<TreatmentConstants.treatmentHolderCount; z++) {
			if (this.game.treatmentHolders[z].startx == x && 
				this.game.treatmentHolders[z].starty == y && this.game.treatmentHolders[z].isEmpty == false) {
				desc = desc + " - " + game.treatmentHolders[z].title ;
			}
		}

		
		
		// check if bodypart here
		for (int z=0; z<PatientConstants.bodyPartCount; z++) {
			if (game.patient.bodyParts[z].startx == x && 
				game.patient.bodyParts[z].starty==y) {
					desc = desc + " - " + game.patient.bodyParts[z].space.description;
				}
		}

		// check board space
		desc = desc + " ("+game.board.bspaces[x,y].description+")";
		return desc;
	}



	void DrawBoard()
	{

		string [,] dboard;
		

		dboard = new string [BoardConstants.boardWidth, BoardConstants.boardHeight];

		// select player char
		string playerChar = "X";
		if (game.player.spacex-game.player.targetx<0) {
			playerChar = BoardConstants.pcplayerright;
		}
		if (game.player.spacex-game.player.targetx>0) {
			 playerChar = BoardConstants.pcplayerleft;
		}
		if (game.player.spacey-game.player.targety<0) {
			playerChar = BoardConstants.pcplayerdown;
		}
		if (game.player.spacey-game.player.targety>0){
			playerChar = BoardConstants.pcplayerup;
		}


		// draw board
		for (int y=0; y< BoardConstants.boardHeight; y++) {
			for (int x=0; x< BoardConstants.boardWidth; x++){
				BoardSpace boardspace = game.board.bspaces[x,y];
				dboard[x,y] = boardspace.character;
			}
		}

		// show body parts
		for (int x=0; x< BoardConstants.boardWidth; x++){
				dboard[game.patient.bodyParts[x].startx,game.patient.bodyParts[x].starty] =
					game.patient.bodyParts[x].space.character;
		}

		// show treatmentholders
		for (int x=0; x< TreatmentConstants.treatmentHolderCount; x++){
			dboard[game.treatmentHolders[x].startx, game.treatmentHolders[x].starty] = game.treatmentHolders[x].space.character;
		}

		// show treatments
		for (int x=0; x< TreatmentConstants.treatmentHolderCount; x++){
			dboard[game.treatments[x].x, game.treatments[x].y] = game.treatments[x].space.character;
		}

		// show chair
		dboard[game.chair.startx,game.chair.starty] = game.chair.space.character;
					
		// place player char
		dboard [game.player.spacex,game.player.spacey] = playerChar;
		
		// draw board
		for (int y=0; y< BoardConstants.boardHeight; y++) {
			string line="";
			for (int x=0; x< BoardConstants.boardWidth; x++){
				line += dboard[x,y];
			}
		Console.WriteLine(line);
		}
		
	}		
}


