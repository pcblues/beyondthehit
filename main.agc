// Project: Beyond The Hit 
// Created: 24-10-21
#option_explicit

// includes only needed once
#include "Types.agc"
#include "Game.agc"
#include "Screen.agc"



// show all errors

SetErrorMode(1)


global game as Game
initGame()
initScreen()

do
	
	drawScreen(game)
	Sync()
loop
