// File: Screen.agc
// Created: 24-10-21
#constant tcplayerup    = "^"
#constant tcplayerdown  = "v"
#constant tcplayerleft  = "<"
#constant tcplayerright = ">"

function drawScreen(pgame as game)
	
	if pgame.uiscreen.isProtoType = true // it knows true = 1
		Print("Prototype UI")
	endif
	Print( "FPS: "+Str(ScreenFPS()) )
	Print( "Update Time: "+Str(GetUpdateTime()))
	Print("Player Position: "+Str(game.player.spacex)+","+Str(game.player.spacey)+" - "+getSpaceType(game.board.spaces[game.player.spacex,game.player.spacey].spacetype))
	Print("Player Facing: "+Str(game.player.targetx)+","+Str(game.player.targety)+" - "+getSpaceType(game.board.spaces[game.player.targetx,game.player.targety].spacetype))
	drawBoard()
	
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

function drawBoard()
	line as String
	
	dboard as string [boardwidth, boardheight]
	
	// select player char
	p as string = "X"
	if (game.player.spacex-game.player.targetx<0) then p = tcplayerright
	if (game.player.spacex-game.player.targetx>0) then p = tcplayerleft
	if (game.player.spacey-game.player.targety<0) then p = tcplayerdown
    	if (game.player.spacey-game.player.targety>0) then p = tcplayerup
    	
	x as integer
	y as integer
 
    	// draw board
	for y = 1 to boardheight
		for x = 1 to boardwidth
			boardspace as BoardSpace 
			boardspace = game.board.spaces[x,y]
			
			dboard[x,y] = boardspace.character
		next
	next
		
    	    	
    // place treatments
    
    	
    	// place player char
    	dboard [game.player.spacex,game.player.spacey] = p

	for y = 1 to boardheight
		line=""
		for x = 1 to boardWidth
			line=line+dboard[x,y]
		next
		Print(line)
	next
	
	// draw board
	for y = 1 to boardheight
		line=""
		for x = 1 to boardWidth
			line=line+dboard[x,y]
		next
		Print(line)
	next

		
endfunction