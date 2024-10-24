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

type Board
	spaces as BoardSpace [boardWidth,boardHeight] // x,y 1-based arrays
endtype

type BoardSpace
	spaceType as Integer
	isPlayerTarget as Integer
endtype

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