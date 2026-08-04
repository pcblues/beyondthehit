// File: 	Game.cs
// Author: 	Mark Osborne
using System.Reflection.Metadata;

namespace beyondthehit;


internal class Game()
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

	int showHints;
	UIScreen uiscreen= new UIScreen();

	Board board = new Board();

	int currentlevel;
	
	int input;
	int lastInput;


	Player player = new Player();
	Patient patient = new Patient();
	Treatment[] treatments = new Treatment[treatmentCount];
	TreatmentHolder[] treatmentHolders = new TreatmentHolder [treatmentHolderCount];
	BodyPart[] bodyParts = new  BodyPart[bodyPartCount];
	Chair chair = new Chair();
	
	string debugMsg ;

	internal Game()
	{
		currentlevel = level1;
		// maybe have a save structure to remember details like this
		showHints = true;
		uiscreen.isProtoType=true;
		player = initPlayer();
		patient = initPatient();
		treatments = initTreatments();
		treatmentHolders = initTreatmentHolders();
		chair = initChair();
		generateTreatments();
		board = initBoardSpaces();
		initPatientHealth();

	}

// update values, etc.
	void processGame() {
		// will update game.player from copy of board
		if ((game.player.spacex == spChairx) && (game.player.spacey==spChairy) {
			game.player.isSitting = true;
		
		}
	}

	void processBoard(){
		processPlayer();
		processGame();
	}
	// move or process action
	void processPlayer(){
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
}






void getInput() {
	// allow UI input for mobile devices later

	int thisInput = noInput;

	if (GetKeyboardExists() == 1)
		if GetRawKeyPressed(KEY_A) or GetRawKeyPressed(KEY_LEFT)
			if game.lastInput <> moveLeft then thisInput = moveLeft
		elseif GetRawKeyPressed(KEY_D) or GetRawKeyPressed(KEY_RIGHT)
			if game.lastInput <> moveRight then thisInput = moveRight
		elseif GetRawKeyPressed(KEY_S) or GetRawKeyPressed(KEY_DOWN)
			if game.lastInput <> moveDown then thisInput = moveDown
		elseif GetRawKeyPressed(KEY_W) or GetRawKeyPressed(KEY_UP)
			if game.lastInput <> moveUp then thisInput = moveUp
		elseif GetRawKeyPressed(KEY_SPACE) or GetRawKeyPressed(KEY_ENTER)
			if game.lastInput <> doAction then thisInput = doAction
		endif
		
			
	endif 
}

// set initial health of patient and body parts
void 	initPatientHealth(){

}



void processAction() {

}


// update values, etc.
void processGame() {
	// will update game.player from copy of board
	if ((game.player.spacex == spChairx) && (game.player.spacey==spChairy) {
		game.player.isSitting = true;
	
	}
}

void processBoard(){
	processPlayer();
	processGame();
}
// move or process action
void processPlayer(){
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


}




