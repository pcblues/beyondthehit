// File: Player.cs
// Author: 	Mark Osborne
namespace beyondthehit;

internal class Player
{
	// pc - player character
	internal string pcplayerup    = "^";
	internal string pcplayerdown  = "v";
	internal string pcplayerleft  = "<";
	internal string pcplayerright = ">";

	internal int spacex;
	internal int spacey;
	internal int targetx;
	internal int targety;
	internal int carrying;
	internal int exhaustion;
	internal bool isSitting;

	Player() {
		// begin sitting on chair facing right
		spacex = ChairConstants.spChairx;
		spacey = ChairConstants.spChairy;
		targetx = spacex + 1;
		targety = spacey;

	}
}



