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


type BoardSpace
	spaceType as Integer
	character as string
	description as string
	isPlayerTarget as Integer
endtype

// will allocation be kept while in game?


bpArmLeft as BoardSpace
bpArmLeft.spacetype = starmLeft
bpArmLeft.character = tcarmleft
bpArmLeft.description = "Left Arm"

bpArmRight as BoardSpace
bpArmRight.spacetype = starmRight
bpArmRight.character = tcarmRight
bpArmRight.description = "Right Arm"

bpLegLeft as BoardSpace
bpLegLeft.spacetype = stlegleft
bpLegLeft.character = tclegleft
bpLegLeft.description = "Left Leg"

bpLegRight as BoardSpace
bpLegRight.spacetype = stlegRight
bpLegRight.character = tclegRight
bpLegRight.description = "Right Leg"

bpStomach as BoardSpace
bpStomach.spacetype = ststomach
bpStomach.character = tcstomach
bpStomach.description = "Stomach"

bpTreatment1 as BoardSpace
bpTreatment1.spacetype = sttreatment1
bpTreatment1.character = tctreatment1
bpTreatment1.description = "Treatment 1"

bpTreatment2 as BoardSpace
bpTreatment2.spacetype = sttreatment2
bpTreatment2.character = tctreatment2
bpTreatment2.description = "Treatment 2"

bpTreatment3 as BoardSpace
bpTreatment3.spacetype = sttreatment3
bpTreatment3.character = tctreatment3
bpTreatment3.description = "Treatment 3"

bpTreatment4 as BoardSpace
bpTreatment4.spacetype = sttreatment4
bpTreatment4.character = tctreatment4
bpTreatment4.description = "Treatment 4"

bpBench as BoardSpace
bpBench.spacetype = stbench
bpBench.character = tcbench
bpBench.description = "Bench"

bpChair as BoardSpace
bpChair.spacetype = stchair
bpChair.character = tcchair
bpChair.description = "Chair"

bpMicrowave as BoardSpace
bpMicrowave.spacetype = stmicrowave
bpMicrowave.character = tcmicrowave
bpMicrowave.description = "Microwave"

bpSink as BoardSpace
bpSink.spaceType = stsink
bpSink.character = tcsink
bpSink.description = "Sink"

bpBlock as Boardspace
bpBlock.spaceType = stblock
bpBlock.character = tcblocked
bpBlock.description = "Wall"

bpEmpty as Boardspace
bpEmpty.spaceType = stempty
bpEmpty.character = tcblank
bpEmpty.description = ""

type BoardPiece
	pieceType as integer
	piecex as integer
	piecey as integer
	description as string
endtype




function getSpaceType(st as integer)
	stype as string = "Unknown"
	select st
		case stplayer: stype = "Player" 
		endcase
		case starmLeft: stype = "Left Arm"
		endcase
		case starmRight: stype = "Right Arm"
		endcase
		case stlegLeft: stype = "Left Leg"
		endcase
		case stlegRight: stype = "Right Leg"
		endcase
		case ststomach: stype = "Stomach"
		endcase
		case sttreatment1: stype = "Treatment 1"
		endcase
		case sttreatment2: stype = "Treatment 2"
		endcase
		case sttreatment3: stype = "Treatment 3"
		endcase
		case sttreatment4: stype = "Treatment 4"
		endcase
		case stbench: stype = "Bench"
		endcase
		case stchair: stype = "Chair"
		endcase
		case stmicrowave: stype = "Microwave"
		endcase
		case stsink: stype = "Sink"
		endcase
		case stblock: stype = "Blocked"
		endcase
		case stempty: stype = "Empty"
		endcase
	endselect
endfunction stype



function initBoardPieces()
	// static board items
	dboard as string [ boardwidth,boardheight ]
	dboard [1,1] = tcblank
	dboard [2,1] = tcblank
	dboard [3,1] = tcblank
	dboard [4,1] = tcblank
	dboard [5,1] = tcblank
	dboard [6,1] = tcblank
	dboard [7,1] = tcblank
	dboard [8,1] = tcblank
	dboard [9,1] = tcblank
	dboard [10,1]= tcblank
	dboard [11,1]= tcblank
	
	dboard [1,1] = tcblank
	dboard [2,2] = tcblank
	dboard [3,2] = tcblank
	dboard [4,2] = tcblank
	dboard [5,2] = tcblank
	dboard [6,2] = tcblank
	dboard [7,2] = tcblank
	dboard [8,2] = tcblank
	dboard [9,2] = tcblank
	dboard [10,2]= tcblank
	dboard [11,2]= tcblank

	dboard [1,3] = tcblocked
	dboard [2,3] = tcblocked
	dboard [3,3] = tcblocked
	dboard [4,3] = tcblocked
	dboard [5,3] = tcblocked
	dboard [6,3] = tchead
	dboard [7,3] = tcblocked
	dboard [8,3] = tcblocked
	dboard [9,3] = tcblocked
	dboard [10,3]= tcblocked
	dboard [11,3]= tcblocked

	dboard [1,4] = tcblocked
	dboard [2,4] = tcsink
	dboard [3,4] = tcfloor
	dboard [4,4] = tcfloor  
	dboard [5,4] = tcarmleft
	dboard [6,4] = tcblank
	dboard [7,4] = tcarmright
	dboard [8,4] = tcfloor
	dboard [9,4] = tcfloor
	dboard [10,4]= tctreatment1
	dboard [11,4]= tcblocked

	dboard [1,5] = tcblocked
	dboard [2,5] = tcbench
	dboard [3,5] = tcfloor
	dboard [4,5] = tcfloor
	dboard [5,5] = tcblocked 
	dboard [6,5] = tcblank
	dboard [7,5] = tcstomach
	dboard [8,5] = tcfloor
	dboard [9,5] = tcfloor
	dboard [10,5]= tctreatment2
	dboard [11,5]= tcblocked

	dboard [1,6] = tcblocked 
	dboard [2,6] = tcmicrowave
	dboard [3,6] = tcfloor
	dboard [4,6] = tcfloor
	dboard [5,6] = tclegleft
	dboard [6,6] = tcblocked
	dboard [7,6] = tclegright
	dboard [8,6] = tcfloor
	dboard [9,6] = tcfloor
	dboard [10,6]= tctreatment3
	dboard [11,6]= tcblocked

	dboard [1,7] = tcblocked
	dboard [2,7] = tcchair
	dboard [3,7] = tcfloor
	dboard [4,7] = tcfloor
	dboard [5,7] = tcfloor
	dboard [6,7] = tcfloor
	dboard [7,7] = tcfloor
	dboard [8,7] = tcfloor
	dboard [9,7] = tcfloor
	dboard [10,7]= tctreatment4
	dboard [11,7]= tcblocked

	dboard [1,8] = tcblocked
	dboard [2,8] = tcblocked
	dboard [3,8] = tcblocked
	dboard [4,8] = tcblocked
	dboard [5,8] = tcblocked
	dboard [6,8] = tcblocked
	dboard [7,8] = tcblocked
	dboard [8,8] = tcblocked
	dboard [9,8] = tcblocked
	dboard [10,8]= tcblocked
	dboard [11,8]= tcblocked


endfunction

function initBoard(level as integer)
	pboard as Board
	pboard.spaces[chairx,chairy].spaceType = stchair
	pboard.spaces[armLeftx,armLefty].spaceType = starmLeft
	pboard.spaces[armRightx,armRighty].spaceType = starmRight
	pboard.spaces[legLeftx,legLefty].spaceType = stlegLeft
	pboard.spaces[legRightx,legRighty].spaceType = stlegRight
	pboard.spaces[stomachx,stomachy].spaceType = ststomach
	pboard.spaces[treatment1x,treatment1y].spaceType = sttreatment1
	pboard.spaces[treatment1x,treatment2y].spaceType = sttreatment2
	if game.currentlevel = level1
		pboard.spaces[treatment1x,treatment3y].spaceType = sttreatment3
		pboard.spaces[treatment4x,treatment4y].spaceType = sttreatment4
	else
		pboard.spaces[treatment1x,treatment3y].spaceType = stblock
		pboard.spaces[treatment4x,treatment4y].spaceType = stblock
	endif		
	pboard.spaces[benchx,benchy].spaceType = stbench
	pboard.spaces[chairx,chairy].spaceType = stchair
	pboard.spaces[microwavex,microwavey].spaceType = stmicrowave
	pboard.spaces[sinkx,sinky].spaceType = stsink
	x as integer
	y as integer
	for y = 1 to boardHeight
		pboard.spaces[1,y].spaceType = stblock
	next
	for x = 1 to boardWidth
		pboard.spaces[x,boardHeight].spaceType = stblock
	next
	pboard.spaces[2,3].spaceType = stblock
	pboard.spaces[3,3].spaceType = stblock
	pboard.spaces[4,3].spaceType = stblock
	pboard.spaces[5,3].spaceType = stblock
	pboard.spaces[7,3].spaceType = stblock
	pboard.spaces[8,3].spaceType = stblock
	pboard.spaces[9,3].spaceType = stblock
	pboard.spaces[10,3].spaceType = stblock
	pboard.spaces[5,5].spaceType = stblock
	pboard.spaces[6,6].spaceType = stblock

	
			
	pboard.spaces[3,4].spaceType = stempty
	pboard.spaces[4,4].spaceType = stempty
	pboard.spaces[8,4].spaceType = stempty
	pboard.spaces[9,4].spaceType = stempty
	pboard.spaces[3,5].spaceType = stempty
	pboard.spaces[4,5].spaceType = stempty
	pboard.spaces[8,5].spaceType = stempty
	pboard.spaces[9,5].spaceType = stempty
	pboard.spaces[3,6].spaceType = stempty
	pboard.spaces[4,6].spaceType = stempty
	pboard.spaces[8,6].spaceType = stempty
	pboard.spaces[9,6].spaceType = stempty
	pboard.spaces[3,7].spaceType = stempty
	pboard.spaces[4,7].spaceType = stempty
	pboard.spaces[5,7].spaceType = stempty
	pboard.spaces[6,7].spaceType = stempty
	pboard.spaces[7,7].spaceType = stempty
	pboard.spaces[8,7].spaceType = stempty
	pboard.spaces[9,7].spaceType = stempty
	
	
endfunction pboard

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