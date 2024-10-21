// File: Screen.agc
// Created: 24-10-21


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
	UseNewDefaultFonts( 1 )
endfunction

function drawBoard(pboard as Board)
	x as integer
	y as integer
	line as String
	for y = 1 to boardHeight
		line = ""
		for x = 1 to boardWidth
			line = line + "*" + " "
		next x
		Print(line)
	next y			
endfunction