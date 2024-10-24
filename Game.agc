// File: game.agc
// Created: 24-10-21

#constant noInput   1
#constant moveUp    2
#constant moveDown  3
#constant moveLeft  4
#constant moveRight 5
#constant doAction  6

#constant level1 1
#constant level2 2

type UIScreen
	isProtoType as integer
endtype

type Game
	showHints as Integer
	uiscreen as UIScreen
	board as Board
	currentlevel as integer
	
	input as Integer
	lastInput as Integer
	
	player as Player
	patient as Patient
	treatment1 as Treatment
	treatment2 as Treatment
	treatment3 as Treatment
	benchLeft as Bench
	benchRight as Bench
	chair as Chair
	microwave as Microwave
	sink as Sink
	
endtype

function initGame()
	game.currentlevel = level1
	// maybe have a save structure to remember details like this
	game.showHints = true
	game.uiscreen.isProtoType=true
	game.board = initBoard(game.currentlevel)
	initPlayer()
endfunction


function getInput()
	// allow UI input for mobile devices later
	thisInput as Integer = noInput
	if GetKeyboardExists() = 1
		if GetRawKeyPressed(KEY_A)
			if game.lastInput <> moveLeft then thisInput = moveLeft
		elseif GetRawKeyPressed(KEY_D)
			if game.lastInput <> moveRight then thisInput = moveRight
		elseif GetRawKeyPressed(KEY_S)
			if game.lastInput <> moveDown then thisInput = moveDown
		elseif GetRawKeyPressed(KEY_W)
			if game.lastInput <> moveUp then thisInput = moveUp
		elseif GetRawKeyPressed(KEY_SPACE)
			if game.lastInput <> doAction then thisInput = doAction
		endif		
		
			
	endif 
	
endfunction thisInput
