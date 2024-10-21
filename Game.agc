// File: game.agc
// Created: 24-10-21

type UIScreen
	isProtoType as integer
endtype

type Game
	showHints as Integer
	uiscreen as UIScreen
	board as Board
endtype

function initGame()
	game.showHints = true
	game.uiscreen.isProtoType=true
	
endfunction

