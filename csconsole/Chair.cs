// Chair.cs
// Author: 	Mark Osborne
namespace beyondthehit;

internal static class ChairConstants
{
	internal const string ccChair = "h";

	// Chair position
	internal const int spChairx = 1;
	internal const int  spChairy =6;

	
}


internal class Chair
{
	public BoardSpace space;
	public int	startx;
	public int starty; 
	public string title; 
	public string description;
	public int isEmpty;

	internal Chair()
		{
		title = "Chair";
		description = "Sit here to rest";
		space = new BoardSpace()
		{
			spaceType = BoardConstants.stchair,
			character = BoardConstants.tcchair,
			description = "Chair"
		};

		startx = ChairConstants.spChairx;
		starty = ChairConstants.spChairy;
		isEmpty = 1;
			
		}
}



