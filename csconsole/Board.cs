// File: Board.cs
// Author: 	Mark Osborne
namespace btw;

class Board()
{
#constant boardWidth 11
#constant boardHeight 8


// spacetype - st
#constant stplayer = 1
#constant starmLeft =2
#constant starmRight =3
#constant stlegLeft =4
#constant stlegRight =5
#constant ststomach =6
#constant stheart = 7
#constant sttreatment1 =8
#constant sttreatment2 =9
#constant sttreatment3 =10
#constant sttreatment4 =11
#constant stbench =12
#constant stchair =13
#constant stmicrowave =14
#constant stsink =15
#constant stblock =16
#constant stempty =17

// piecetype - pt
#constant ptTourniquet 1
#constant ptBandage 2
#constant ptGauze 3
#constant ptAntiseptic 4
#constant ptAntibiotics 5

// piece and space characters tc - text character
#constant tclegright    = "\"
#constant tclegleft     = "/"
#constant tcstomach     = "o"
#constant tcarmright    = "-"
#constant tcarmleft     = "-"
#constant tcheart       = "&"
//#constant tcchair       = "h"
//#constant tcmicrowave   = "m"
//#constant tcsink        = "s"
//#constant tcbench   = "="
#constant tcfloor       = " "
#constant tcblocked     = "."
//#constant tctreatment1  = "1"
//#constant tctreatment2  = "2"
//#constant tctreatment3  = "3"
//#constant tctreatment4  = "4"
#constant tcblank       = " "
#constant tchead        = "@"

#constant tcbandage = "B"
#constant tcgauze = "G"
#constant tctorniquet = "T"
#constant tcantibiotics = "A"
#constant tcantiseptic = "S"

type Board
	bspaces as BoardSpace [boardWidth,boardHeight] // x,y 1-based arrays

endtype

// Board Space
type BoardSpace
	spaceType as Integer
	character as string
	description as string
endtype

	
}








function initBoardSpaces()
	board as Board
	// static board items
	bsBlock as Boardspace
	bsBlock.spaceType = stblock
	bsBlock.character = tcblocked
	bsBlock.description = "Block"
	
	bsEmpty as Boardspace
	bsEmpty.spaceType = stempty
	bsEmpty.character = tcblank
	bsEmpty.description = "Blank"

	bsHead as Boardspace
	bsHead.spaceType = stempty
	bsHead.character = tchead
	bsHead.description = "Head"

	board.bspaces [1,1] = bsEmpty
	board.bspaces [2,1] = bsEmpty
	board.bspaces [3,1] = bsEmpty
	board.bspaces [4,1] = bsEmpty
	board.bspaces [5,1] = bsEmpty
	board.bspaces [6,1] = bsEmpty
	board.bspaces [7,1] = bsEmpty
	board.bspaces [8,1] = bsEmpty
	board.bspaces [9,1] = bsEmpty
	board.bspaces [10,1]= bsEmpty
	board.bspaces [11,1]= bsEmpty
	
	board.bspaces [1,1] = bsEmpty
	board.bspaces [2,2] = bsEmpty
	board.bspaces [3,2] = bsEmpty
	board.bspaces [4,2] = bsEmpty
	board.bspaces [5,2] = bsEmpty
	board.bspaces [6,2] = bsEmpty
	board.bspaces [7,2] = bsEmpty
	board.bspaces [8,2] = bsEmpty
	board.bspaces [9,2] = bsEmpty
	board.bspaces [10,2]= bsEmpty
	board.bspaces [11,2]= bsEmpty

	board.bspaces [1,3] = bsBlock
	board.bspaces [2,3] = bsBlock
	board.bspaces [3,3] = bsBlock
	board.bspaces [4,3] = bsBlock
	board.bspaces [5,3] = bsBlock
	board.bspaces [6,3] = bsHead
	board.bspaces [7,3] = bsBlock
	board.bspaces [8,3] = bsBlock
	board.bspaces [9,3] = bsBlock
	board.bspaces [10,3]= bsBlock
	board.bspaces [11,3]= bsBlock

	board.bspaces [1,4] = bsBlock
	board.bspaces [2,4] = bsBlock
	board.bspaces [3,4] = bsEmpty
	board.bspaces [4,4] = bsEmpty  
	board.bspaces [5,4] = bsBlock
	board.bspaces [6,4] = bsBlock
	board.bspaces [7,4] = bsBlock
	board.bspaces [8,4] = bsEmpty
	board.bspaces [9,4] = bsEmpty
	board.bspaces [10,4]= bsBlock
	board.bspaces [11,4]= bsBlock

	board.bspaces [1,5] = bsBlock
	board.bspaces [2,5] = bsBlock
	board.bspaces [3,5] = bsEmpty
	board.bspaces [4,5] = bsEmpty
	board.bspaces [5,5] = bsBlock 
	board.bspaces [6,5] = bsBlock
	board.bspaces [7,5] = bsBlock
	board.bspaces [8,5] = bsEmpty
	board.bspaces [9,5] = bsEmpty
	board.bspaces [10,5]= bsBlock
	board.bspaces [11,5]= bsBlock

	board.bspaces [1,6] = bsBlock 
	board.bspaces [2,6] = bsBlock
	board.bspaces [3,6] = bsEmpty
	board.bspaces [4,6] = bsEmpty
	board.bspaces [5,6] = bsBlock
	board.bspaces [6,6] = bsBlock
	board.bspaces [7,6] = bsBlock
	board.bspaces [8,6] = bsEmpty
	board.bspaces [9,6] = bsEmpty
	board.bspaces [10,6]= bsBlock
	board.bspaces [11,6]= bsBlock

	board.bspaces [1,7] = bsBlock
	board.bspaces [2,7] = bsEmpty
	board.bspaces [3,7] = bsEmpty
	board.bspaces [4,7] = bsEmpty
	board.bspaces [5,7] = bsEmpty
	board.bspaces [6,7] = bsEmpty
	board.bspaces [7,7] = bsEmpty
	board.bspaces [8,7] = bsEmpty
	board.bspaces [9,7] = bsEmpty
	board.bspaces [10,7] =bsBlock
	board.bspaces [11,7]= bsBlock

	board.bspaces [1,8] = bsBlock
	board.bspaces [2,8] = bsBlock
	board.bspaces [3,8] = bsBlock
	board.bspaces [4,8] = bsBlock
	board.bspaces [5,8] = bsBlock
	board.bspaces [6,8] = bsBlock
	board.bspaces [7,8] = bsBlock
	board.bspaces [8,8] = bsBlock
	board.bspaces [9,8] = bsBlock
	board.bspaces [10,8]= bsBlock
	board.bspaces [11,8]= bsBlock


endfunction board


function processBoard()
	processPlayer()
	processGame()
endfunction

// move or process action
function processPlayer()
	if game.input <> noInput
		if game.input = doAction
			// base action on contents of facing square and currently holding
			processAction()
		else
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
		endif

		
	endif 
	
endfunction

function processAction()

endfunction

// update values, etc.
function processGame()
	// will update game.player from copy of board
	if game.player.spacex = spChairx and game.player.spacey=spChairy
		game.player.isSitting = true
	endif
endfunction

