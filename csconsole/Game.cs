// File: 	Game.cs
// Author: 	Mark Osborne
using System;
using System.Reflection.Metadata;

namespace beyondthehit;


internal class Game
{
	const int noInput   = 1;
	const int moveUp    = 2;
	const int moveDown  = 3;
	const int moveLeft  = 4;
	const int moveRight = 5;
	const int doAction  = 6;

	const int level1 = 1;
	const int level2 = 2;

	float startTime;
	internal int timeElapsed; 

	bool showHints;

	UIScreen uiscreen;

	Screen screen;

	internal Board board;

	int currentlevel;
	
	int input;
	int lastInput;


	internal Player player = new Player();
	internal Patient patient = new Patient();
	internal Treatment[] treatments = new Treatment[TreatmentConstants.treatmentCount];
	internal TreatmentHolder[] treatmentHolders = new TreatmentHolder [TreatmentConstants.treatmentHolderCount];
	internal BodyPart[] bodyParts = new  BodyPart[PatientConstants.bodyPartCount];
	internal Chair chair = new Chair();
	
	internal string debugMsg = "" ;

	internal Game()
	{
		currentlevel = level1;
		// maybe have a save structure to remember details like this
		showHints = true;
		uiscreen = new UIScreen(true);
		screen = new Screen(uiscreen.isProtoType, this);
		board = new Board();

		initPatientHealth();

	}

	internal void GameLoop(){
		screen.DrawScreen();
		lastInput = input;
		input = GetInput();
		ProcessPlayer();
		ProcessGame();
	}

	// update values, etc.
	internal void ProcessGame() {
		// will update game.player from copy of board
		if ((player.spacex == ChairConstants.spChairx) && (player.spacey== ChairConstants.spChairy)) {
			player.isSitting = true;
		}
	}

	internal void ProcessAction() {

	}

	// move or process action
	internal void ProcessPlayer(){
		if (input != noInput) {
			// base action on contents of facing square and currently holding
			if (input == doAction) {
				ProcessAction();
			}
			else
			{
				// get possible move
				bool mightmove  = false;
				int possiblex  = 0;
				int possibley  = 0;
				
				switch(input)
				{
					case moveUp:
						possiblex = 0;
						possibley = -1;
						mightmove = true;
						break;
					case moveDown:
						possiblex = 0;
						possibley = 1;
						mightmove = true;
						break;
					case moveLeft:
						possiblex = -1;
						possibley = 0;
						mightmove = true;
						break;
					case moveRight:
						possiblex = 1;
						possibley = 0;
						mightmove = true;
						break;
				}

				if (mightmove){
					// check if legal
					if (board.bspaces[player.spacex+possiblex,player.spacey+possibley].spaceType== BoardConstants.stempty) {
						player.spacex = player.spacex+possiblex;
						player.spacey = player.spacey+possibley;

					}
				}
				// change facing anyway				
				player.targetx = player.spacex+possiblex;
				player.targety = player.spacey+possibley;
			}

		}

	}





	internal int GetInput() {
		// allow UI input for mobile devices later

		//int thisInput = noInput;
		int thisInput = Console.Read();

		if (thisInput == KeyCodes.KEY_A || thisInput == KeyCodes.KEY_LEFT ) {
			thisInput = moveLeft;
		} else if (thisInput == KeyCodes.KEY_D || thisInput == KeyCodes.KEY_RIGHT ) {
			thisInput = moveRight;
		} else if (thisInput == KeyCodes.KEY_S || thisInput == KeyCodes.KEY_DOWN ) {
			thisInput = moveDown;
		} else if (thisInput == KeyCodes.KEY_W || thisInput == KeyCodes.KEY_UP ) {
			thisInput = moveUp;
		} else if (thisInput == KeyCodes.KEY_SPACE || thisInput == KeyCodes.KEY_ENTER ) {
			thisInput = doAction;

		};
		return thisInput;
	}

	// set initial health of patient and body parts
	void 	initPatientHealth(){

	}


}







