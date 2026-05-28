// Chair.cs
// Author: 	Mark Osborne
namespace btw;


namespace btw;

internal class Chair
{

public static const string ccChair = "h";

// Chair position
public static const string spChairx = 2;
public static const string  spChairy =7;

public BoardSpace space;
public int	startx;
public int starty; 
public string title; 
public string description;
public int isEmpty;

public Chair()
	{
	title = "Chair";
	description = "Sit here to rest";
	space.spaceType = stChair;
	space.character = ccChair;
	startx = spChairx;
	starty = spChairy;
	isEmpty = 1;
		
	}

	
}


