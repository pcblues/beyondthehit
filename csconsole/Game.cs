// File: 	Game.cs
// Author: 	Mark Osborne
namespace btw;

class Game()
{
	
}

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
	startTime as float
	timeElapsed as integer

	showHints as Integer
	uiscreen as UIScreen
	board as Board
	currentlevel as integer
	
	input as Integer
	lastInput as Integer


	player as Player
	patient as Patient
	treatments as Treatment[treatmentCount]
	treatmentHolders as TreatmentHolder[treatmentHolderCount]
	bodyParts as BodyPart[bodyPartCount]
	chair as Chair
	
	debugMsg as string

endtype

function initGame()
	game.currentlevel = level1
	// maybe have a save structure to remember details like this
	game.showHints = true
	game.uiscreen.isProtoType=true
	game.player = initPlayer()
	game.patient = initPatient()
	game.treatments = initTreatments()
	game.treatmentHolders = initTreatmentHolders()
	game.chair = initChair()
	generateTreatments()
	game.board = initBoardSpaces()

	initPatientHealth()

endfunction


function getInput()
	// allow UI input for mobile devices later
	thisInput as Integer = noInput
	if GetKeyboardExists() = 1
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
	
endfunction thisInput

// set initial health of patient and body parts
function 	initPatientHealth()

endfunction
