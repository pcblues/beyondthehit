// File: Board.cs
// Author: 	Mark Osborne
namespace BTH;

// Board Space
class BoardSpace
{
	internal int spaceType;
	internal string character;
	internal string description;
}
	

class Board
{
	const int boardWidth=11;
	const int boardHeight=8;

	// spacetype - st
	const int stplayer = 1;
	const int starmLeft =2;
	const int starmRight =3;
	const int stlegLeft =4;
	const int stlegRight =5;
	const int ststomach =6;
	const int stheart = 7;
	const int sttreatment1 =8;
	const int sttreatment2 =9;
	const int sttreatment3 =10;
	const int sttreatment4 =11;
	const int stbench =12;
	const int stchair =13;
	const int stmicrowave =14;
	const int stsink =15;
	const int stblock =16;
	const int stempty =17;

	// piecetype - pt
	const int ptTourniquet = 1;
	const int ptBandage = 2;
	const int ptGauze = 3;
	const int ptAntiseptic = 4;
	const int ptAntibiotics = 5;

	// piece and space characters tc - text character
	const string tclegright    = "\\";
	const string tclegleft     = "/";
	const string tcstomach     = "o";
	const string tcarmright    = "-";
	const string tcarmleft     = "-";
	const string tcheart       = "&";
	//const string tcchair       = "h";
	//const string tcmicrowave   = "m";
	//const string tcsink        = "s";
	//const string tcbench   = "=";
	const string tcfloor       = " ";
	const string tcblocked     = ".";
	//const string tctreatment1  = "1";
	//const string tctreatment2  = "2";
	//const string tctreatment3  = "3";
	//const string tctreatment4  = "4";
	const string tcblank       = " ";
	const string tchead        = "@";

	const string tcbandage = "B";
	const string tcgauze = "G";
	const string tctorniquet = "T";
	const string tcantibiotics = "A";
	const string tcantiseptic = "S";


	BoardSpace[,] bspaces= new BoardSpace[boardWidth, boardHeight]; // x, y

};


// static board items
BoardSpace bsBlock = new BoardSpace {
	spaceType = stblock;
	character = tcblocked;
	description = "Block";
};

BoardSpace bsEmpty = new BoardSpace {
	spaceType = stempty;
	character = tcblank;
	description = "Blank";
};

BoardSpace bsHead = new BoardSpace {
	spaceType = stempty;
	character = tchead;
	description = "Head";
};


Board board = new Board{

	bspaces [1,1] = bsEmpty;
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



