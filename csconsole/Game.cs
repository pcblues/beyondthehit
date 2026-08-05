// File: 	Game.cs
// Author: 	Mark Osborne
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
	int timeElapsed; 

	bool showHints;

	UIScreen uiscreen;

	Screen screen;

	Board board;

	int currentlevel;
	
	int input;
	int lastInput;


	Player player = new Player();
	Patient patient = new Patient();
	Treatment[] treatments = new Treatment[TreatmentConstants.treatmentCount];
	TreatmentHolder[] treatmentHolders = new TreatmentHolder [TreatmentConstants.treatmentHolderCount];
	BodyPart[] bodyParts = new  BodyPart[PatientConstants.bodyPartCount];
	Chair chair = new Chair();
	
	string debugMsg ;

	internal Game()
	{
		currentlevel = level1;
		// maybe have a save structure to remember details like this
		showHints = true;
		uiscreen = new UIScreen(true);
		screen = new Screen(uiscreen.isProtoType);
		board = new Board();

		initPatientHealth();

	}

	internal void GameLoop(){
		lastInput = input;
		input = GetInput();
		ProcessPlayer();
		ProcessGame();
	}

	// update values, etc.
	internal void ProcessGame() {
		// will update game.player from copy of board
		if ((player.spacex == spChairx) && (player.spacey==spChairy) {
			player.isSitting = true;
		}
	}

	// move or process action
	void ProcessPlayer(){
		if (game.input != noInput) {
			// base action on contents of facing square and currently holding
			if (game.input = doAction) {
				processAction();
			}
			else
			{
				// get possible move
				mightmove as integer = false
				possiblex as integer = 0
				possibley as integer = 0
				select game.input
					
					case moveUp:
						possiblex = 0
						possibley = -1
						mightmove = true
					endcase
					case moveDown:
						possiblex = 0
						possibley = 1
						mightmove = true
					endcase
					case moveLeft:
						possiblex = -1
						possibley = 0
						mightmove = true
					endcase
					case moveRight:
						possiblex = 1
						possibley = 0
						mightmove = true
					endcase
				endselect
				if mightmove
					// check if legal
					if game.board.bspaces[game.player.spacex+possiblex,game.player.spacey+possibley].spaceType=stempty 
					game.player.spacex = game.player.spacex+possiblex
					game.player.spacey = game.player.spacey+possibley
					endif
				endif
				// change facing anyway				
				game.player.targetx = game.player.spacex+possiblex
				game.player.targety = game.player.spacey+possibley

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







