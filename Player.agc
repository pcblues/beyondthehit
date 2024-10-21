// File: Player.agc
// Created: 24-10-21

type Player
	spacex as Integer
	spacey as Integer
	targetx as Integer
	targety as Integer
	carrying as Integer
	exhaustion as Integer // can define constants
	isSitting as Integer
endtype


function initPlayer()
	// begin sitting on chair facing right
	game.player.spacex = chairx
	game.player.spacey = chairy
	game.player.targetx = game.player.spacex + 1
	game.player.targety = game.player.spacey
endfunction

