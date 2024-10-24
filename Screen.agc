// File: Screen.agc
// Created: 24-10-21
#constant tcplayerup    = "^"
#constant tcplayerdown  = "v"
#constant tcplayerleft  = "<"
#constant tcplayerright = ">"
#constant tclegright    = "\"
#constant tclegleft     = "/"
#constant tcstomach     = "o"
#constant tcarmright    = "-"
#constant tcarmleft     = "-"
#constant tchead        = "@"
#constant tcchair       = "h"
#constant tcmicrowave   = "m"
#constant tcsink        = "s"
#constant tcbench   = "="
#constant tcfloor       = " "
#constant tcblocked     = "."
#constant tctreatment1  = "1"
#constant tctreatment2  = "2"
#constant tctreatment3  = "3"
#constant tctreatment4  = "4"
#constant tcblank       = " "

#constant tcbandage = "B"
#constant tcgauze = "G"
#constant tctorniquet = "T"
#constant tcantibiotics = "A"
#constant tcantiseptic = "S"

function drawScreen(pgame as game)
	
	if pgame.uiscreen.isProtoType = true // it knows true = 1
		Print("Prototype UI")
	endif
	Print( "FPS: "+Str(ScreenFPS()) )
	Print( "Update Time: "+Str(GetUpdateTime()))
	Print("Player Position: "+Str(game.player.spacex)+","+Str(game.player.spacey)+" - "+getSpaceType(game.board.spaces[game.player.spacex,game.player.spacey].spacetype))
	Print("Player Facing: "+Str(game.player.targetx)+","+Str(game.player.targety)+" - "+getSpaceType(game.board.spaces[game.player.targetx,game.player.targety].spacetype))
	drawBoard(pgame.board)
	
endfunction

function initScreen()
	// set window properties
	SetWindowTitle( "Beyond The Hit" )
	SetWindowSize( 1024, 768, 0 )
	SetWindowAllowResize( 1 ) // allow the user to resize the window

	// set display properties
	SetVirtualResolution( 1024, 768 ) // doesn't have to match the window
	SetOrientationAllowed( 1, 1, 1, 1 ) // allow both portrait and landscape on mobile devices
	SetSyncRate( 30, 0 ) // 30fps instead of 60 to save battery
	SetScissor( 0,0,0,0 ) // use the maximum available screen space, no black borders
	UseNewDefaultFonts( 0 )
endfunction

function drawBoard(pboard as Board)
	line as String
	// static board items
	dboard as string [ boardwidth,boardheight ]
	dboard [1,1] = tcblank
	dboard [2,1] = tcblank
	dboard [3,1] = tcblank
	dboard [4,1] = tcblank
	dboard [5,1] = tcblank
	dboard [6,1] = tcblank
	dboard [7,1] = tcblank
	dboard [8,1] = tcblank
	dboard [9,1] = tcblank
	dboard [10,1]= tcblank
	dboard [11,1]= tcblank
	
	dboard [1,1] = tcblank
	dboard [2,2] = tcblank
	dboard [3,2] = tcblank
	dboard [4,2] = tcblank
	dboard [5,2] = tcblank
	dboard [6,2] = tcblank
	dboard [7,2] = tcblank
	dboard [8,2] = tcblank
	dboard [9,2] = tcblank
	dboard [10,2]= tcblank
	dboard [11,2]= tcblank

	dboard [1,3] = tcblocked
	dboard [2,3] = tcblocked
	dboard [3,3] = tcblocked
	dboard [4,3] = tcblocked
	dboard [5,3] = tcblocked
	dboard [6,3] = tchead
	dboard [7,3] = tcblocked
	dboard [8,3] = tcblocked
	dboard [9,3] = tcblocked
	dboard [10,3]= tcblocked
	dboard [11,3]= tcblocked

	dboard [1,4] = tcblocked
	dboard [2,4] = tcsink
	dboard [3,4] = tcfloor
	dboard [4,4] = tcfloor  
	dboard [5,4] = tcarmleft
	dboard [6,4] = tcblank
	dboard [7,4] = tcarmright
	dboard [8,4] = tcfloor
	dboard [9,4] = tcfloor
	dboard [10,4]= tctreatment1
	dboard [11,4]= tcblocked

	dboard [1,5] = tcblocked
	dboard [2,5] = tcbench
	dboard [3,5] = tcfloor
	dboard [4,5] = tcfloor
	dboard [5,5] = tcblocked 
	dboard [6,5] = tcblank
	dboard [7,5] = tcstomach
	dboard [8,5] = tcfloor
	dboard [9,5] = tcfloor
	dboard [10,5]= tctreatment2
	dboard [11,5]= tcblocked

	dboard [1,6] = tcblocked 
	dboard [2,6] = tcmicrowave
	dboard [3,6] = tcfloor
	dboard [4,6] = tcfloor
	dboard [5,6] = tclegleft
	dboard [6,6] = tcblocked
	dboard [7,6] = tclegright
	dboard [8,6] = tcfloor
	dboard [9,6] = tcfloor
	dboard [10,6]= tctreatment3
	dboard [11,6]= tcblocked

	dboard [1,7] = tcblocked
	dboard [2,7] = tcchair
	dboard [3,7] = tcfloor
	dboard [4,7] = tcfloor
	dboard [5,7] = tcfloor
	dboard [6,7] = tcfloor
	dboard [7,7] = tcfloor
	dboard [8,7] = tcfloor
	dboard [9,7] = tcfloor
	dboard [10,7]= tctreatment4
	dboard [11,7]= tcblocked

	dboard [1,8] = tcblocked
	dboard [2,8] = tcblocked
	dboard [3,8] = tcblocked
	dboard [4,8] = tcblocked
	dboard [5,8] = tcblocked
	dboard [6,8] = tcblocked
	dboard [7,8] = tcblocked
	dboard [8,8] = tcblocked
	dboard [9,8] = tcblocked
	dboard [10,8]= tcblocked
	dboard [11,8]= tcblocked

	// select player char
	p as string = "X"
	if (game.player.spacex-game.player.targetx<0) then p = tcplayerright
	if (game.player.spacex-game.player.targetx>0) then p = tcplayerleft
	if (game.player.spacey-game.player.targety<0) then p = tcplayerdown
    	if (game.player.spacey-game.player.targety>0) then p = tcplayerup
    	// place player char
    	dboard [game.player.spacex,game.player.spacey] = p

	x as integer
	y as integer
	for y = 1 to boardheight
		line=""
		for x = 1 to boardWidth
			line=line+dboard[x,y]
		next
		Print(line)
	next
		
		
endfunction