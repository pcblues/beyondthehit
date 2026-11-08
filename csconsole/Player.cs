// File: Player.cs
// Author: 	Mark Osborne
namespace beyondthehit;

internal class Player
{
	internal int spacex;
	internal int spacey;
	internal int targetx;
	internal int targety;
	internal int carrying;
	internal int exhaustion;
	internal bool isSitting;

	internal Player() {
		// begin sitting on chair facing right
		spacex = ChairConstants.spChairx;
		spacey = ChairConstants.spChairy;
		targetx = spacex + 1;
		targety = spacey;
		carrying = -1000;
		exhaustion = -1000;
		

	}
}



