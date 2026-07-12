// File: 	Game.cs
// Author: 	Mark Osborne
using System.Reflection.Metadata;

namespace beyondthehit;


class Game()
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

Board board = new Board{
    bspaces[1,1] = BoardConstants.bsEmpty;
	bspaces [2,1] = bsEmpty;
	bspaces [3,1] = bsEmpty;
	bspaces [4,1] = bsEmpty;
	bspaces [5,1] = bsEmpty;
	bspaces [6,1] = bsEmpty;
	bspaces [7,1] = bsEmpty;
	bspaces [8,1] = bsEmpty;
	bspaces [9,1] = bsEmpty;
	bspaces [10,1]= bsEmpty;
	bspaces [11,1]= bsEmpty;
	
	bspaces [1,1] = bsEmpty;
	bspaces [2,2] = bsEmpty;
	bspaces [3,2] = bsEmpty;
	bspaces [4,2] = bsEmpty;
	bspaces [5,2] = bsEmpty;
	bspaces [6,2] = bsEmpty;
	bspaces [7,2] = bsEmpty;
	bspaces [8,2] = bsEmpty;
	bspaces [9,2] = bsEmpty;
	bspaces [10,2]= bsEmpty;
	bspaces [11,2]= bsEmpty;

	bspaces [1,3] = bsBlock;
	bspaces [2,3] = bsBlock;
	bspaces [3,3] = bsBlock;
	bspaces [4,3] = bsBlock;
	bspaces [5,3] = bsBlock;
	bspaces [6,3] = bsHead;
	bspaces [7,3] = bsBlock;
	bspaces [8,3] = bsBlock;
	bspaces [9,3] = bsBlock;
	bspaces [10,3]= bsBlock;
	bspaces [11,3]= bsBlock;

	bspaces [1,4] = bsBlock;
	bspaces [2,4] = bsBlock;
	bspaces [3,4] = bsEmpty;
	bspaces [4,4] = bsEmpty; 
	bspaces [5,4] = bsBlock;
	bspaces [6,4] = bsBlock;
	bspaces [7,4] = bsBlock;
	bspaces [8,4] = bsEmpty;
	bspaces [9,4] = bsEmpty;
	bspaces [10,4]= bsBlock;
	bspaces [11,4]= bsBlock;

	bspaces [1,5] = bsBlock;
	bspaces [2,5] = bsBlock;
	bspaces [3,5] = bsEmpty;
	bspaces [4,5] = bsEmpty;
	bspaces [5,5] = bsBlock;
	bspaces [6,5] = bsBlock;
	bspaces [7,5] = bsBlock;
	bspaces [8,5] = bsEmpty;
	bspaces [9,5] = bsEmpty;
	bspaces [10,5]= bsBlock;
	bspaces [11,5]= bsBlock;

	bspaces [1,6] = bsBlock;
	bspaces [2,6] = bsBlock;
	bspaces [3,6] = bsEmpty;
	bspaces [4,6] = bsEmpty;
	bspaces [5,6] = bsBlock;
	bspaces [6,6] = bsBlock;
	bspaces [7,6] = bsBlock;
	bspaces [8,6] = bsEmpty;
	bspaces [9,6] = bsEmpty;
	bspaces [10,6]= bsBlock;
	bspaces [11,6]= bsBlock;

	bspaces [1,7] = bsBlock;
	bspaces [2,7] = bsEmpty;
	bspaces [3,7] = bsEmpty;
	bspaces [4,7] = bsEmpty;
	bspaces [5,7] = bsEmpty;
	bspaces [6,7] = bsEmpty;
	bspaces [7,7] = bsEmpty;
	bspaces [8,7] = bsEmpty;
	bspaces [9,7] = bsEmpty;
	bspaces [10,7] =bsBlock;
	bspaces [11,7]= bsBlock;

	bspaces [1,8] = bsBlock;
	bspaces [2,8] = bsBlock;
	bspaces [3,8] = bsBlock;
	bspaces [4,8] = bsBlock;
	bspaces [5,8] = bsBlock;
	bspaces [6,8] = bsBlock;
	bspaces [7,8] = bsBlock;
	bspaces [8,8] = bsBlock;
	bspaces [9,8] = bsBlock;
	bspaces [10,8]= bsBlock;
	bspaces [11,8]= bsBlock;

}


void  initGame(){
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




