// Project: Beyond The Hit 
// Created: 24-10-21
#option_explicit

// includes only needed once
#include "Board.agc"
#include "Player.agc"
#include "Patient.agc"
#include "Types.agc"
#include "Game.agc"
#include "Screen.agc"
#include "Treatment.agc"
#include "TreatmentHolder.agc"
#include "Chair.agc"



// show all errors
SetErrorMode(1)



showIntro as integer = true

global game as Game
initGame()
initScreen()

input as Integer
lastInput as Integer

game.startTime = Timer()
if showIntro = true 
	showTheIntro()
endif
	

do
	game.timeElapsed = timer() - game.startTime
	game.input = getInput()
	processBoard()
	drawScreen()
	Sync()
loop

function showTheIntro()
	exitNow as Integer = false
	// based on timer, show the frames
	do
		exitNow = true
		if exitNow = true
			exit
	endif
	
	Sync()	
	loop
	
endfunction