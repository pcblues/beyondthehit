// File: Chair.agc
// Created: 24-11-04

// cc - Chair character

#constant ccChair = "h"

// Chair position
#constant spChairx = 2
#constant spChairy =7



type Chair
	space as BoardSpace
	startx as integer
	starty as integer
	title as string
	description as string
	isEmpty as integer
endtype


function initChair()
	chair as Chair
	chair.title = "Chair"
	chair.description = "Sit here to rest"
	chair.space.spaceType = stChair
	chair.space.character = ccChair
	chair.startx = spChairx
	chair.starty = spChairy
	chair.isEmpty = true
	
endfunction chair



