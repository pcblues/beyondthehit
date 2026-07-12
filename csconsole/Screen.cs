// File: Screen.cs
// Author: 	Mark Osborne
namespace beyondthehit;

class Screen()
{


void drawScreen()
{
	
	if (game.uiscreen.isProtoType = true) { // it knows true = 1
		Console.WriteLine("Prototype UI");
	}

	
	//Console.WriteLine( "FPS: "+Str(ScreenFPS()) )
	//Console.WriteLine( "Update Time: "+Str(GetUpdateTime()))
	Console.WriteLine("Player Position: "+Str(game.player.spacex)+","+Str(game.player.spacey)+" - "+getSpaceDescription(game.player.spacex,game.player.spacey))
	Console.WriteLine("Player Facing: "+Str(game.player.targetx)+","+Str(game.player.targety)+" - "+getSpaceDescription(game.player.targetx,game.player.targety))
	Console.WriteLine("Debug Message: "+game.debugMsg)
	Console.WriteLine("Time elapsed: "+ Str(game.timeElapsed))
	drawBoard();

}

void getSpaceDescription(int x, int y)
{
	string desc;
	int z;
	
	// check if chair
	if game.chair.startx=x and game.chair.starty = y 
		desc = desc + " - " + game.chair.title
	endif
	
	// check if treatment here
	for z = 1 to treatmentCount
		if game.treatments[z].x = x and game.treatments[z].y=y 
			desc = desc + " - " + game.treatments[z].treatmentType.title 
		endif
	next

	// check if treatmentholder here
	for z = 1 to treatmentHolderCount
		if game.treatmentHolders[z].startx = x and game.treatmentHolders[z].starty = y and game.treatmentHolders[z].isEmpty = false
			desc = desc + " - " + game.treatmentHolders[z].title 
		endif
	next
	
	
	// check if bodypart here
	for z = 1 to bodyPartCount
		if game.patient.bodyParts[z].startx = x and game.patient.bodyParts[z].starty=y
			desc = desc + " - " + game.patient.bodyParts[z].space.description
		endif
	next

	// check board space
	desc = desc + " ("+game.board.bspaces[x,y].description+")"
}


function initScreen()
{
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
}

function drawBoard()
{
	line as String;
	
	dboard as string [boardwidth, boardheight]
	
	// select player char
	p as string = "X"
	if (game.player.spacex-game.player.targetx<0) then p = pcplayerright
	if (game.player.spacex-game.player.targetx>0) then p = pcplayerleft
	if (game.player.spacey-game.player.targety<0) then p = pcplayerdown
    	if (game.player.spacey-game.player.targety>0) then p = pcplayerup



	x as integer
	y as integer
	boardspace as BoardSpace

	// draw board
	for y = 1 to boardheight
		for x = 1 to boardwidth
			boardspace = game.board.bspaces[x,y]
			dboard[x,y] = boardspace.character
		next
	next

    // show body parts
	for x = 1 to bodyPartCount
		dboard[game.patient.bodyParts[x].startx, game.patient.bodyParts[x].starty] = game.patient.bodyParts[x].space.character
	next

	// show treatmentholders
	for x = 1 to treatmentHolderCount
		dboard[game.treatmentHolders[x].startx, game.treatmentHolders[x].starty] = game.treatmentHolders[x].space.character
	next

    // show treatments
    for x = 1 to treatmentCount
    		dboard[game.treatments[x].x, game.treatments[x].y] = game.treatments[x].space.character
    	next

    	// show chair
    	dboard[game.chair.startx,game.chair.starty] = game.chair.space.character
    	    	
    
    	
	// place player char
    dboard [game.player.spacex,game.player.spacey] = p
	
	// draw board
	for y = 1 to boardheight
		line=""
		for x = 1 to boardWidth
			line=line+dboard[x,y]
		next
		Console.WriteLine(line)
	next

		
}


