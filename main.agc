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



// show all errors
SetErrorMode(1)


global game as Game
initGame()
initScreen()

input as Integer
lastInput as Integer

game.startTime = Timer()

do
	game.timeElapsed = timer() - game.startTime
	game.input = getInput()
	processBoard()
	drawScreen()
	Sync()
loop
