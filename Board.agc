// File: Board.agc
// Created: 24-10-21

#constant boardWidth 11
#constant boardHeight 8


// spacetype - st
#constant stplayer = 1
#constant starmLeft =2
#constant starmRight =3
#constant stlegLeft =4
#constant stlegRight =5
#constant ststomach =6
#constant sttreatment1 =7
#constant sttreatment2 =8
#constant sttreatment3 =9
#constant sttreatment4 =10
#constant stbench =11
#constant stchair =12
#constant stmicrowave =13
#constant stsink =14
#constant stblock =15
#constant stempty =16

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
#constant tchead        = "@"
#constant tcchair       = "h"
#constant tcmicrowave   = "m"
#constant tcsink        = "s"
#constant tcbench   = "="
#constant tcfloor       = " "
#constant tcblocked     = "."
#constant tctreatment1  = "1"
#constant tctreatment2  = "2"
#constant tctreatment3  = "3"
#constant tctreatment4  = "4"
#constant tcblank       = " "

#constant tcbandage = "B"
#constant tcgauze = "G"
#constant tctorniquet = "T"
#constant tcantibiotics = "A"
#constant tcantiseptic = "S"

type Board
	spaces as BoardSpace [boardWidth,boardHeight] // x,y 1-based arrays

endtype

// Board Space
type BoardSpace
	spaceType as Integer
	character as string
	description as string
endtype


global bsBlock as Boardspace
bsBlock.spaceType = stblock
bsBlock.character = tcblocked
bsBlock.description = "Block"

global bsEmpty as Boardspace
bsEmpty.spaceType = stempty
bsEmpty.character = tcblank
bsEmpty.description = ""







function initBoardSpaces()
	// static board items
	board as Board
	
	board.spaces [1,1] = bsEmpty
	board.spaces [2,1] = bsEmpty
	board.spaces [3,1] = bsEmpty
	board.spaces [4,1] = bsEmpty
	board.spaces [5,1] = bsEmpty
	board.spaces [6,1] = bsEmpty
	board.spaces [7,1] = bsEmpty
	board.spaces [8,1] = bsEmpty
	board.spaces [9,1] = bsEmpty
	board.spaces [10,1]= bsEmpty
	board.spaces [11,1]= bsEmpty
	
	board.spaces [1,1] = bsEmpty
	board.spaces [2,2] = bsEmpty
	board.spaces [3,2] = bsEmpty
	board.spaces [4,2] = bsEmpty
	board.spaces [5,2] = bsEmpty
	board.spaces [6,2] = bsEmpty
	board.spaces [7,2] = bsEmpty
	board.spaces [8,2] = bsEmpty
	board.spaces [9,2] = bsEmpty
	board.spaces [10,2]= bsEmpty
	board.spaces [11,2]= bsEmpty

	board.spaces [1,3] = bsBlock
	board.spaces [2,3] = bsBlock
	board.spaces [3,3] = bsBlock
	board.spaces [4,3] = bsBlock
	board.spaces [5,3] = bsBlock
	board.spaces [6,3] = bsEmpty
	board.spaces [7,3] = bsBlock
	board.spaces [8,3] = bsBlock
	board.spaces [9,3] = bsBlock
	board.spaces [10,3]= bsBlock
	board.spaces [11,3]= bsBlock

	board.spaces [1,4] = bsBlock
	board.spaces [2,4] = bsEmpty
	board.spaces [3,4] = bsEmpty
	board.spaces [4,4] = bsEmpty  
	board.spaces [5,4] = bsEmpty
	board.spaces [6,4] = bsEmpty
	board.spaces [7,4] = bsEmpty
	board.spaces [8,4] = bsEmpty
	board.spaces [9,4] = bsEmpty
	board.spaces [10,4]= bsEmpty
	board.spaces [11,4]= bsBlock

	board.spaces [1,5] = bsBlock
	board.spaces [2,5] = bsEmpty
	board.spaces [3,5] = bsEmpty
	board.spaces [4,5] = bsEmpty
	board.spaces [5,5] = bsBlock 
	board.spaces [6,5] = bsEmpty
	board.spaces [7,5] = bsEmpty
	board.spaces [8,5] = bsEmpty
	board.spaces [9,5] = bsEmpty
	board.spaces [10,5]= bsEmpty
	board.spaces [11,5]= bsBlock

	board.spaces [1,6] = bsBlock 
	board.spaces [2,6] = bsEmpty
	board.spaces [3,6] = bsEmpty
	board.spaces [4,6] = bsEmpty
	board.spaces [5,6] = bsEmpty
	board.spaces [6,6] = bsBlock
	board.spaces [7,6] = bsEmpty
	board.spaces [8,6] = bsEmpty
	board.spaces [9,6] = bsEmpty
	if game.currentlevel = level1
		board.spaces [10,6]= bsEmpty
	else
		board.spaces [10,6] = bsBlock
	endif		
	board.spaces [11,6]= bsBlock

	board.spaces [1,7] = bsBlock
	board.spaces [2,7] = bsEmpty
	board.spaces [3,7] = bsEmpty
	board.spaces [4,7] = bsEmpty
	board.spaces [5,7] = bsEmpty
	board.spaces [6,7] = bsEmpty
	board.spaces [7,7] = bsEmpty
	board.spaces [8,7] = bsEmpty
	board.spaces [9,7] = bsEmpty
	if game.currentlevel = level1
		board.spaces [10,7]= bsEmpty
	else
		board.spaces [10,7] = bsBlock
	endif		
	board.spaces [11,7]= bsBlock

	board.spaces [1,8] = bsBlock
	board.spaces [2,8] = bsBlock
	board.spaces [3,8] = bsBlock
	board.spaces [4,8] = bsBlock
	board.spaces [5,8] = bsBlock
	board.spaces [6,8] = bsBlock
	board.spaces [7,8] = bsBlock
	board.spaces [8,8] = bsBlock
	board.spaces [9,8] = bsBlock
	board.spaces [10,8]= bsBlock
	board.spaces [11,8]= bsBlock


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
				if game.board.spaces[game.player.spacex+possiblex,game.player.spacey+possibley].spaceType=stempty 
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

