// File: Player.cs
// Author: 	Mark Osborne
namespace beyondthehit;

internal class Player
{
	internal int spacex;
	internal int spacey;
	internal int targetx;
	internal int targety;
	internal string playerChar = ">"; // initial facing
	internal List<Treatment> holding = [];
	internal int holdingCapacity = 1;
	internal int exhaustion;
	internal bool isSitting;

	internal Player() {
		// begin sitting on chair facing right
		spacex = ChairConstants.spChairx;
		spacey = ChairConstants.spChairy;
		targetx = spacex + 1;
		targety = spacey;
		exhaustion = -1000;
	}
}



