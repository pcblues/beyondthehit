// File: Board.agc
// Created: 24-10-21

#constant boardWidth 11
#constant boardHeight 8



#constant sinkx = 2
#constant sinky = 4
#constant benchx = 2
#constant benchy = 5
#constant microwavex = 2
#constant microwavey = 6
#constant chairx = 2
#constant chairy =7
#constant armLeftx = 5
#constant armLefty = 4
#constant legLeftx = 5
#constant legLefty = 6
#constant armRightx = 7
#constant armRighty = 4
#constant legRightx = 7
#constant legRighty = 6
#constant stomachx = 7
#constant stomachy = 5
#constant treatment1x = 10
#constant treatment1y = 4
#constant treatment2x = 10
#constant treatment2y = 5
#constant treatment3x = 10
#constant treatment3y = 6
#constant treatment4x = 10
#constant treatment4y = 7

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
	pieces as Boardpiece [50]
endtype

// Board Space
type BoardSpace
	spaceType as Integer
	character as string
	description as string
	isPlayerTarget as Integer
endtype

// will allocation be kept while in game?
global bpArmLeft as BoardSpace
bpArmLeft.spacetype = starmLeft
bpArmLeft.character = tcarmleft
bpArmLeft.description = "Left Arm"

global bpArmRight as BoardSpace
bpArmRight.spacetype = starmRight
bpArmRight.character = tcarmRight
bpArmRight.description = "Right Arm"

global bpLegLeft as BoardSpace
bpLegLeft.spacetype = stlegleft
bpLegLeft.character = tclegleft
bpLegLeft.description = "Left Leg"

global bpLegRight as BoardSpace
bpLegRight.spacetype = stlegRight
bpLegRight.character = tclegRight
bpLegRight.description = "Right Leg"

global bpStomach as BoardSpace
bpStomach.spacetype = ststomach
bpStomach.character = tcstomach
bpStomach.description = "Stomach"

global bpTreatment1 as BoardSpace
bpTreatment1.spacetype = sttreatment1
bpTreatment1.character = tctreatment1
bpTreatment1.description = "Treatment 1"

global bpTreatment2 as BoardSpace
bpTreatment2.spacetype = sttreatment2
bpTreatment2.character = tctreatment2
bpTreatment2.description = "Treatment 2"

global bpTreatment3 as BoardSpace
bpTreatment3.spacetype = sttreatment3
bpTreatment3.character = tctreatment3
bpTreatment3.description = "Treatment 3"

global bpTreatment4 as BoardSpace
bpTreatment4.spacetype = sttreatment4
bpTreatment4.character = tctreatment4
bpTreatment4.description = "Treatment 4"

global bpBench as BoardSpace
bpBench.spacetype = stbench
bpBench.character = tcbench
bpBench.description = "Bench"

global bpChair as BoardSpace
bpChair.spacetype = stchair
bpChair.character = tcchair
bpChair.description = "Chair"

global bpMicrowave as BoardSpace
bpMicrowave.spacetype = stmicrowave
bpMicrowave.character = tcmicrowave
bpMicrowave.description = "Microwave"

global bpSink as BoardSpace
bpSink.spaceType = stsink
bpSink.character = tcsink
bpSink.description = "Sink"

global bpBlock as Boardspace
bpBlock.spaceType = stblock
bpBlock.character = tcblocked
bpBlock.description = "Block"

global bpEmpty as Boardspace
bpEmpty.spaceType = stempty
bpEmpty.character = tcblank
bpEmpty.description = ""

global bpHead as Boardspace
bpHead.spaceType = stempty
bpHead.character = tchead
bpHead.description = "Head"


function initBoardSpaces()
	// static board items
	
	
	game.board.spaces [1,1] = bpEmpty
	game.board.spaces [2,1] = bpEmpty
	game.board.spaces [3,1] = bpEmpty
	game.board.spaces [4,1] = bpEmpty
	game.board.spaces [5,1] = bpEmpty
	game.board.spaces [6,1] = bpEmpty
	game.board.spaces [7,1] = bpEmpty
	game.board.spaces [8,1] = bpEmpty
	game.board.spaces [9,1] = bpEmpty
	game.board.spaces [10,1]= bpEmpty
	game.board.spaces [11,1]= bpEmpty
	
	game.board.spaces [1,1] = bpEmpty
	game.board.spaces [2,2] = bpEmpty
	game.board.spaces [3,2] = bpEmpty
	game.board.spaces [4,2] = bpEmpty
	game.board.spaces [5,2] = bpEmpty
	game.board.spaces [6,2] = bpEmpty
	game.board.spaces [7,2] = bpEmpty
	game.board.spaces [8,2] = bpEmpty
	game.board.spaces [9,2] = bpEmpty
	game.board.spaces [10,2]= bpEmpty
	game.board.spaces [11,2]= bpEmpty

	game.board.spaces [1,3] = bpBlock
	game.board.spaces [2,3] = bpBlock
	game.board.spaces [3,3] = bpBlock
	game.board.spaces [4,3] = bpBlock
	game.board.spaces [5,3] = bpBlock
	game.board.spaces [6,3] = bphead
	game.board.spaces [7,3] = bpBlock
	game.board.spaces [8,3] = bpBlock
	game.board.spaces [9,3] = bpBlock
	game.board.spaces [10,3]= bpBlock
	game.board.spaces [11,3]= bpBlock

	game.board.spaces [1,4] = bpBlock
	game.board.spaces [2,4] = bpsink
	game.board.spaces [3,4] = bpEmpty
	game.board.spaces [4,4] = bpEmpty  
	game.board.spaces [5,4] = bparmleft
	game.board.spaces [6,4] = bpEmpty
	game.board.spaces [7,4] = bparmright
	game.board.spaces [8,4] = bpEmpty
	game.board.spaces [9,4] = bpEmpty
	game.board.spaces [10,4]= bptreatment1
	game.board.spaces [11,4]= bpBlock

	game.board.spaces [1,5] = bpBlock
	game.board.spaces [2,5] = bpbench
	game.board.spaces [3,5] = bpEmpty
	game.board.spaces [4,5] = bpEmpty
	game.board.spaces [5,5] = bpBlock 
	game.board.spaces [6,5] = bpEmpty
	game.board.spaces [7,5] = bpstomach
	game.board.spaces [8,5] = bpEmpty
	game.board.spaces [9,5] = bpEmpty
	game.board.spaces [10,5]= bptreatment2
	game.board.spaces [11,5]= bpBlock

	game.board.spaces [1,6] = bpBlock 
	game.board.spaces [2,6] = bpmicrowave
	game.board.spaces [3,6] = bpEmpty
	game.board.spaces [4,6] = bpEmpty
	game.board.spaces [5,6] = bplegleft
	game.board.spaces [6,6] = bpBlock
	game.board.spaces [7,6] = bplegright
	game.board.spaces [8,6] = bpEmpty
	game.board.spaces [9,6] = bpEmpty
	if game.currentlevel = level1
		game.board.spaces [10,6]= bptreatment3
	else
		game.board.spaces [10,6] = bpBlock
	endif		
	game.board.spaces [11,6]= bpBlock

	game.board.spaces [1,7] = bpBlock
	game.board.spaces [2,7] = bpchair
	game.board.spaces [3,7] = bpEmpty
	game.board.spaces [4,7] = bpEmpty
	game.board.spaces [5,7] = bpEmpty
	game.board.spaces [6,7] = bpEmpty
	game.board.spaces [7,7] = bpEmpty
	game.board.spaces [8,7] = bpEmpty
	game.board.spaces [9,7] = bpEmpty
	if game.currentlevel = level1
		game.board.spaces [10,7]= bptreatment4
	else
		game.board.spaces [10,7] = bpBlock
	endif		
	game.board.spaces [11,7]= bpBlock

	game.board.spaces [1,8] = bpBlock
	game.board.spaces [2,8] = bpBlock
	game.board.spaces [3,8] = bpBlock
	game.board.spaces [4,8] = bpBlock
	game.board.spaces [5,8] = bpBlock
	game.board.spaces [6,8] = bpBlock
	game.board.spaces [7,8] = bpBlock
	game.board.spaces [8,8] = bpBlock
	game.board.spaces [9,8] = bpBlock
	game.board.spaces [10,8]= bpBlock
	game.board.spaces [11,8]= bpBlock


endfunction


function processBoard(pboard as Board)
	movePlayer()
	
	// will update game.player from copy of board
	if game.player.spacex = chairx and game.player.spacey=chairy
		game.player.isSitting = true
	endif
endfunction

function movePlayer()
	if game.input <> noInput
		if game.input = doAction
			// base action on facing square and currently holding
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

// Board Pieces - they move
type BoardPiece
	pieceType as integer
	piecex as integer
	piecey as integer
	description as string
endtype


function initBoardPieces()
if game.currentlevel=level1

else

endif
endfunction

