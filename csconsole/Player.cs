// File: Player.cs
// Author: 	Mark Osborne
namespace beyondthehit;

class Player()
{

}
// pc - player character
#constant pcplayerup    = "^"
#constant pcplayerdown  = "v"
#constant pcplayerleft  = "<"
#constant pcplayerright = ">"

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
	player as Player
	// begin sitting on chair facing right
	player.spacex = spChairx
	player.spacey = spChairy
	player.targetx = player.spacex + 1
	player.targety = player.spacey
endfunction player

