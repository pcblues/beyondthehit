// File: 	Game.cs
// Author: 	Mark Osborne
using static beyondthehit.BoardConstants;
using static beyondthehit.KeyCodes;
using static beyondthehit.PatientConstants;
using System;
using System.IO.Compression;
using System.Reflection.Metadata;
using Microsoft.VisualBasic;
using System.Formats.Tar;

namespace beyondthehit;


internal class Game
{
	const int noInput   = 1;
	const int moveUp    = 2;
	const int moveDown  = 3;
	const int moveLeft  = 4;
	const int moveRight = 5;
	const int doAction  = 6;

	const int level1 = 1;
	const int level2 = 2;

	internal bool countingTurn = false;
	internal DateTime startTime = DateTime.Now;
    internal double timeElapsed = 0;

    internal bool showHints = false;

	internal bool gameOver = false;

	internal bool showHelp = false;
	internal bool showBoard = false;

	internal UIScreen uiscreen ;

	internal Screen screen;

	internal Board board;

	internal int currentLevel = level1;

    int input;
	int lastInput;

	// turn-based game info
	int gameTurn = 1;

	internal string lastPlayerActionStatus = "";


	internal Player player = new();
	internal Patient patient = new();
	internal List<TreatmentType> treatmentTypes = [];
	internal List<Treatment> treatments = [];
	internal List<TreatmentHolder> treatmentHolders =  [];
	internal Chair chair = new();

    internal string debugMsg = "";

	internal Game()
	{
		// maybe have a save structure to remember details like this
		showHints = true;
		uiscreen = new UIScreen(true);
		screen = new Screen(uiscreen.isProtoType, this);
		board = new Board();

		// use this when varying starting values 
		InitPatientHealth();

		// Add TreatmentHolders
		// depending on level
		TreatmentHolder bench = new (TreatmentConstants.thtBench);
		treatmentHolders.Add(bench);

		treatmentHolders.Add(new (TreatmentConstants.thtMicrowave));
		treatmentHolders.Add(new (TreatmentConstants.thtSink));
		treatmentHolders.Add(new (TreatmentConstants.thtTreatment1));
		treatmentHolders.Add(new (TreatmentConstants.thtTreatment2));
		treatmentHolders.Add(new (TreatmentConstants.thtTreatment3));
		treatmentHolders.Add(new (TreatmentConstants.thtTreatment4));

		InitTreatmentPlacement();
	}

	internal void GameLoop(){
		while (!gameOver)
		{
			countingTurn = false;
			screen.DrawScreen();
			lastPlayerActionStatus = "";
			lastInput = input;
			input = GetInput();
			ProcessPlayerInput();
			ProcessGameInput();
			// only change values if turn has advanced
			if (countingTurn)
			{
				GameValueChangeEngine();
			}
		}
		GameReport();
	}

	// update values, etc. after screen draw, input, player move/action
	internal void ProcessGameInput()
	{
		// check for game function key presses 
		// space/enter action handled in ProcessAction
		switch (input)
		{
			// /,? 	show help
			case KeyCodes.KEY_DIVIDE:
			case KeyCodes.KEY_QMARK:
				showHelp = true;
				break;

			// h  hide treatments
			case KeyCodes.KEY_H:
				showBoard = true;
				break;

	    }


	}

	// base player's action on contents of facing square and item currently held
	internal void ProcessPlayerAction()
	{
		// if you a holding a treatment, then apply the item to the facing space
		// are they at their limit?
		// can they accept this type?

		Treatment treatment;
		// TODO: factor out functions to the classes later when you encapsulate the object data
		if (player.holding.Count > 0)
		{
			// assume player only holds one treatment
			treatment = player.holding[^1];
			lastPlayerActionStatus = "You can't put the "+ treatment.treatmentType.title +" there.";
			// process the passing from player to target (treatment holders or body parts only)
			foreach (TreatmentHolder treatmentHolder in treatmentHolders)
			{
				if ((treatmentHolder.startx == player.targetx) && (treatmentHolder.starty == player.targety))
				{
					// are they at their limit?
					if (treatmentHolder.holding.Count < treatmentHolder.holdingCapacity)
					{

						// can they accept this type?
						bool canAccept = false;
						foreach (TreatmentType treatmentType in treatmentHolder.holds)
						{
							if (treatmentType.ttype == treatment.treatmentType.ttype)
							{
								canAccept = true;
							}
						}
						if (canAccept)
						{
							// check player exhaustion
							if (player.exhaustion <= treatmentHolder.maxDoctorExhaustion)
							{
								player.holding.Remove(treatment);
								treatmentHolder.holding.Add(treatment);
								lastPlayerActionStatus = "Put " + treatment.treatmentType.title +
								treatmentHolder.putAdjective + treatmentHolder.title;
								countingTurn = true;
							}
							else
							{
								lastPlayerActionStatus = "You are too exhausted." +
								$" Sit down and wait to get your exhaustion under {treatmentHolder.maxDoctorExhaustion+1}";
							}
						}
						else
						{
							lastPlayerActionStatus = "You can't put a "+treatment.treatmentType.title+" there.";
						}
					}
					else
					{
						lastPlayerActionStatus = "You can't put more treatments there.";
					}
				}
			}

			foreach (BodyPart bodyPart in patient.bodyParts)
			{
				if ((bodyPart.startx == player.targetx) && (bodyPart.starty == player.targety))
				{
					// are they at their limit?
					if (bodyPart.holding.Count < bodyPart.holdingCapacity)
					{

						// can they accept this type?
						bool canAccept = false;
						foreach (TreatmentType treatmentType in bodyPart.holds)
						{
							if (treatmentType.ttype == treatment.treatmentType.ttype)
							{
								canAccept = true;
							}
						}
						if (canAccept)
						{
							// check player exhaustion
							if (player.exhaustion <= treatment.maxDoctorExhaustion)
							{
								player.holding.Remove(treatment);
								bodyPart.holding.Add(treatment);
								countingTurn = true;
								// TODO: fix adjectives based on treatmentholder?
								lastPlayerActionStatus = "Put " + treatment.treatmentType.title +
								" on " + bodyPart.title;
							}
							else
							{
								lastPlayerActionStatus = "You are too exhausted." +
								" Sit down and wait to get your exhaustion under" +
								$" { treatment.maxDoctorExhaustion + 1}";
							}
						}
						else
						{
							lastPlayerActionStatus = "You can't put a "+treatment.treatmentType.title+" there.";
						}
					}
					else
					{
						lastPlayerActionStatus = "You can't put more treatments there.";
					}
				}
			}

		}
		else 	// if you are not holding an item, then act on the item you are facing
		{
			// check if the receiving space has items (treatment holders or body parts only)
			// if there are item(s) take the last one [^1]
			lastPlayerActionStatus = "Nothing to pick up.";
			// TODO: factor out repetitive code to functions before encapsulating things properly

			// is player at their limit?
			if (player.holding.Count < player.holdingCapacity)
			{
				// process the passing from target  (treatment holders or body parts only) to player
				foreach (TreatmentHolder treatmentHolder in treatmentHolders)
				{
					if ((treatmentHolder.startx == player.targetx) && (treatmentHolder.starty == player.targety))
					{
						// does target have any items?
						if (treatmentHolder.holding.Count > 0 )
						{
							treatment = treatmentHolder.holding[^1];
							treatmentHolder.holding.Remove(treatment);
							player.holding.Add(treatment);
							lastPlayerActionStatus = "Picked up " +
							treatment.treatmentType.title + " from "+treatmentHolder.title;
						}
					}
				}

				foreach (BodyPart bodyPart in patient.bodyParts)
				{
					if ((bodyPart.startx == player.targetx) && (bodyPart.starty == player.targety))
					{
						// does target have any items?
						if (bodyPart.holding.Count > 0 )
						{
							treatment = bodyPart.holding[^1];
							bodyPart.holding.Remove(treatment);
							player.holding.Add(treatment);
							lastPlayerActionStatus = "Removed " + treatment.treatmentType.title +
							" from "+bodyPart.title;
						}
					}
				}
			}

		}

	}

	// move or process action
	internal void ProcessPlayerInput(){
		if (input != noInput)
		{
			if (input == doAction) {
				ProcessPlayerAction();
			}
			// waiting will progress turn counter
			else if (input == KEY_Z)
			{
				countingTurn = true;
				lastPlayerActionStatus = "Waiting...";
			}
			else
			{
				// get possible move
				bool mightmove  = false;
				int possiblex  = 0;
				int possibley  = 0;

                switch (input)
				{
					case moveUp:
						possiblex = 0;
						possibley = -1;
						mightmove = true;
						break;
					case moveDown:
						possiblex = 0;
						possibley = 1;
						mightmove = true;
						break;
					case moveLeft:
						possiblex = -1;
						possibley = 0;
						mightmove = true;
						break;
					case moveRight:
						possiblex = 1;
						possibley = 0;
						mightmove = true;
						break;
				}

				if (mightmove)
				{
					// update lastSpacex even if no move to show when stationary, like a pad of paper
					player.lastSpacex = player.spacex;
					player.lastSpacey = player.spacey;

					// check if legal
					if (board.bspaces[player.spacex + possiblex, player.spacey + possibley].spaceType == BoardConstants.stempty)
					{
						player.spacex += possiblex;
						player.spacey += possibley;

					}
					else // target space not empty
					{

						// we can factor the functionality out later

						// Cycle the treatments
						// Only do this if you didn't move or change direction from last time 
						bool moved = (player.spacex != player.lastSpacex) || (player.spacey != player.lastSpacey);

						// get the target space
						int targetx = player.spacex + possiblex;
						int targety = player.spacey + possibley;

						// next player char
						string nextPlayerChar = "";
						if (player.spacex < targetx) {
							nextPlayerChar = BoardConstants.pcplayerright;
						}
						if (player.spacex > targetx) {
							nextPlayerChar = BoardConstants.pcplayerleft;
						}
						if (player.spacey < targety) {
							nextPlayerChar = BoardConstants.pcplayerdown;
						}
						if (player.spacey > targety)
						{
							nextPlayerChar = BoardConstants.pcplayerup;
						}
						bool rotated = (nextPlayerChar != player.playerChar);

						if (!moved && !rotated){
							// if facing a space holding multiple items, rotate the items
							// currently no function for "What is at this space?"

							// if treatment holder or body part, check for holding
							// if more than one holding, remove the bottom and add to the top
							foreach (TreatmentHolder treatmentHolder in treatmentHolders)
							{
								if ((treatmentHolder.startx == targetx) && (treatmentHolder.starty == targety))
								{
									if (treatmentHolder.holding.Count > 1)
									{
										Treatment treatment = treatmentHolder.holding[^1];
										treatmentHolder.holding.Remove(treatment);
										treatmentHolder.holding.Insert(0,treatment);
									}
								}
							}

							foreach (BodyPart bodyPart in patient.bodyParts)
							{
								if ((bodyPart.startx == targetx) && (bodyPart.starty == targety))
								{
									if (bodyPart.holding.Count > 1)
									{
										Treatment treatment = bodyPart.holding[^1];
										bodyPart.holding.Remove(treatment);
										bodyPart.holding.Insert(0,treatment);
									}
								}
							}

						}

					}

					// change facing only if trying to move, even if not going to move
					player.targetx = player.spacex+possiblex;
					player.targety = player.spacey + possibley;

				}

				// select player char
				if (player.spacex < player.targetx) {
					player.playerChar = BoardConstants.pcplayerright;
				}
				if (player.spacex > player.targetx) {
					player.playerChar = BoardConstants.pcplayerleft;
				}
				if (player.spacey < player.targety) {
					player.playerChar = BoardConstants.pcplayerdown;
				}
				if (player.spacey > player.targety)
                {
					player.playerChar = BoardConstants.pcplayerup;
				}

				// will update game.player from copy of board
				if ((player.spacex == ChairConstants.spChairx) && (player.spacey== ChairConstants.spChairy)) {
					player.isSitting = true;
					player.playerChar = BoardConstants.pcplayerright;
					player.targetx = player.spacex+1;
					player.targety = player.spacey+0;
				}

			}

		}

	}





	internal int GetInput() {
		// allow UI input for mobile devices later

		ConsoleKeyInfo thisKey = Console.ReadKey(intercept:true);
		int thisInput = (int)thisKey.KeyChar;
		if (thisInput==0) thisInput = (int)thisKey.Key;

		// exit app
		if (thisInput == KeyCodes.KEY_Q)
		{
			// TODO Provide an option?
			Environment.Exit(0);
		}

		if (thisInput == KeyCodes.KEY_A || thisInput == KeyCodes.KEY_LEFT ) {
			thisInput = moveLeft;
		} else if (thisInput == KeyCodes.KEY_D || thisInput == KeyCodes.KEY_RIGHT ) {
			thisInput = moveRight;
		} else if (thisInput == KeyCodes.KEY_S || thisInput == KeyCodes.KEY_DOWN ) {
			thisInput = moveDown;
		} else if (thisInput == KeyCodes.KEY_W || thisInput == KeyCodes.KEY_UP ) {
			thisInput = moveUp;
		} else if (thisInput == KeyCodes.KEY_SPACE || thisInput == KeyCodes.KEY_ENTER ) {
			thisInput = doAction;

		}
		return thisInput;
	}

	// set initial health of patient and body parts
	void InitPatientHealth()
	{

	}

	void InitTreatmentPlacement()
	{
		if (currentLevel == level1)
		{
			// Available level 1
			// Tourniquet
			// Bandage
			// Gauze			

			TreatmentHolder bench = FindTreatmentHolder(TreatmentConstants.thtBench);

			// Add Treatments to bench
			bench.holding.Add(new Treatment(TreatmentConstants.ttTourniquet));
			bench.holding.Add(new Treatment(TreatmentConstants.ttBandage));
			bench.holding.Add(new Treatment(TreatmentConstants.ttBandage));
			bench.holding.Add(new Treatment(TreatmentConstants.ttBandage));
			bench.holding.Add(new Treatment(TreatmentConstants.ttBandage));
			bench.holding.Add(new Treatment(TreatmentConstants.ttGauze));
			bench.holding.Add(new Treatment(TreatmentConstants.ttDefib));
			bench.isEmpty = false;


		}
		if (currentLevel == level2)
		{
			// Available level 2
			// Antiseptic
			// Antibiotics
		}

	}

	internal TreatmentHolder FindTreatmentHolder(int treatmentHolderType)
	{
		TreatmentHolder result = new(TreatmentConstants.thtNone);

		foreach (TreatmentHolder treatmentHolder in treatmentHolders)
		{
			if (treatmentHolder.thType == treatmentHolderType)
			{
				result = treatmentHolder;
			}
		}
		return result;
	}


	internal string GetSpaceDescriptionTopTreatment(int x, int y)
	{
		string desc = "";

        // check if treatmentholder here
        foreach (TreatmentHolder treatmentHolder in treatmentHolders){
			if (treatmentHolder.startx == x &&
				treatmentHolder.starty == y)
			{
				if (treatmentHolder.holding.Count > 0)
				{
					Treatment treatment = treatmentHolder.holding[^1];
					desc += treatment.GetInformationShort("");
				}
			}
		}

		// check if bodypart here
		foreach (BodyPart bodyPart in patient.bodyParts)
		{
			if (bodyPart.startx == x &&
				bodyPart.starty == y)
			{
				if (bodyPart.holding.Count > 0)
				{
					Treatment treatment = bodyPart.holding[^1];
					desc += treatment.GetInformationShort("");
				}
			}
		}

		if (desc.Length==0)
		{
			desc = "Nothing";
		}
		desc += Environment.NewLine;
		return desc;
	}



string GetSpaceDescriptionShort(int x, int y)
	{
		string desc = "";

		// check if chair
		if (chair.startx==x && chair.starty == y ){
			desc = chair.title+Environment.NewLine;
		}

        // check if treatmentholder here
        foreach (TreatmentHolder treatmentHolder in treatmentHolders){
			if (treatmentHolder.startx == x &&
				treatmentHolder.starty == y ) {
				desc += treatmentHolder.GetInformation("");
			}
		}

		// check if bodypart here
		foreach (BodyPart bodyPart in patient.bodyParts)
		{
			if (bodyPart.startx == x &&
				bodyPart.starty==y) {
				desc = desc + bodyPart.space.description+Environment.NewLine;
			}
		}

		// check board space
		if (desc.Length == 0)
		{
			desc = board.bspaces[x, y].description+Environment.NewLine;
		}

		return desc;
	}


	string GetSpaceDescription(int x, int y)
	{
		string desc = "";

		// check if chair
		if (chair.startx==x && chair.starty == y ){
			desc = chair.title;
		}


        // check if treatmentholder here
        foreach (TreatmentHolder treatmentHolder in treatmentHolders){
			if (treatmentHolder.startx == x &&
				treatmentHolder.starty == y ) {
				desc += treatmentHolder.GetInformation("");
				foreach (Treatment treatment in treatmentHolder.holding)
				{
					//desc += "  - " + treatment.treatmentType.description+
					//Environment.NewLine;
					desc += treatment.GetInformation("    ");
				}
			}
		}

		// check if bodypart here
		foreach (BodyPart bodyPart in patient.bodyParts)
		{
			if (bodyPart.startx == x &&
				bodyPart.starty==y) {
				desc = desc + bodyPart.space.description+Environment.NewLine;
				foreach (Treatment treatment in bodyPart.holding)
				{
					desc = desc +
					treatment.treatmentType.description+
					Environment.NewLine;
				}
			}
		}

		// check board space
		if (desc.Length == 0) desc = board.bspaces[x,y].description;
		return desc;
	}



	internal String GetInformation()
	{
		string information = Environment.NewLine;
        const string spacer = "    ";

		if (input == KeyCodes.KEY_L)
		{
			// show legend
			information += "LEGEND:" + Environment.NewLine + Environment.NewLine;
			information += Environment.NewLine +spacer+"BOARD: " + Environment.NewLine;
			information += spacer+spacer+"Chair:             h" + Environment.NewLine;
			information += spacer+spacer+"Invalid Character: ?" + Environment.NewLine;
			information += Environment.NewLine +spacer+"BODY: " + Environment.NewLine;
			information += spacer+spacer+"Head:              @" + Environment.NewLine;
			information += spacer+spacer+"Arm:               -" + Environment.NewLine;
			information += spacer+spacer+"Leg:               / \\" + Environment.NewLine;
			information += spacer+spacer+"Heart:             &" + Environment.NewLine;
			information += spacer+spacer+"Stomach:           o" + Environment.NewLine;
			information +=  Environment.NewLine+spacer+"TREATMENT HOLDERS: " + Environment.NewLine;
			information += spacer+spacer+"Bench:             =" + Environment.NewLine;
			information += spacer+spacer+"Microwave:         m" + Environment.NewLine;
			information += spacer+spacer+"Sink:              s" + Environment.NewLine;
			information += spacer+spacer+"Treatment Area:    1 2 3 4" + Environment.NewLine;
			information += Environment.NewLine + spacer + "TREATMENTS: " + Environment.NewLine + Environment.NewLine;
			information += spacer+spacer+"Bandage:           B" + Environment.NewLine;
			information += spacer+spacer+"Gauze:             G" + Environment.NewLine;
			information += spacer+spacer+"Torniquet:         T" + Environment.NewLine;
			information += spacer+spacer+"Antibiotics:       A" + Environment.NewLine;
			information += spacer+spacer+"Antiseptic:        S" + Environment.NewLine;
			information += spacer+spacer+"Defib:             D" + Environment.NewLine;
			information += Environment.NewLine+ spacer+"PLAYER: " + Environment.NewLine + Environment.NewLine;
			information += spacer+spacer+"Player:            < > ^ v" + Environment.NewLine;
			information += Environment.NewLine + Environment.NewLine;

		}
		if (input == KeyCodes.KEY_TICK||
			input == KeyCodes.KEY_1)
		{
			information += "GAME INFORMATION:" + Environment.NewLine + Environment.NewLine;
			information += "Debug Message: "+ debugMsg + Environment.NewLine;
			information += "Time elapsed: "+ timeElapsed + Environment.NewLine;
			information += "Current Level: "+ currentLevel.ToString() + Environment.NewLine;
			information += "Start Time: "+ startTime.ToString() + Environment.NewLine;
			information += "Show Hints: "+ showHints.ToString() + Environment.NewLine;
			information += Environment.NewLine + Environment.NewLine;

		}

		if (input == KeyCodes.KEY_TICK||
			input == KeyCodes.KEY_0 )
		{
			information += "TREATMENT HOLDERS:" + Environment.NewLine + Environment.NewLine;
			foreach (TreatmentHolder treatmentHolder in treatmentHolders)
			{
				information += treatmentHolder.GetInformation("");

				foreach (Treatment treatment in treatmentHolder.holding)
				{
					information += treatment.GetInformation(spacer);
				}
				information += Environment.NewLine;
			}
			information += Environment.NewLine;

		}
		if (input == KeyCodes.KEY_TICK ||
			input == KeyCodes.KEY_3 )
		{
			information += "PATIENT:" + Environment.NewLine + Environment.NewLine;
			information += patient.GetInformation(spacer);
			information += Environment.NewLine;
		}


		if (input == KeyCodes.KEY_TICK ||
			input == KeyCodes.KEY_4  ||
			input == KeyCodes.KEY_5  ||
			input == KeyCodes.KEY_6  ||
			input == KeyCodes.KEY_7  ||
			input == KeyCodes.KEY_8 ||
			input == KeyCodes.KEY_9)
        {
            information += "BODY PART:" + Environment.NewLine + Environment.NewLine;
        }

        foreach (BodyPart bodyPart in patient.bodyParts)
		{
			if (input == KeyCodes.KEY_TICK ||
				(input == KeyCodes.KEY_4 &&
				bodyPart.bodyParttype==PatientConstants.bptArmLeft) ||
				(input == KeyCodes.KEY_5 &&
				bodyPart.bodyParttype==PatientConstants.bptArmRight) ||
				(input == KeyCodes.KEY_6 &&
				bodyPart.bodyParttype==PatientConstants.bptLegLeft) ||
				(input == KeyCodes.KEY_7 &&
				bodyPart.bodyParttype==PatientConstants.bptLegRight) ||
				(input == KeyCodes.KEY_8 &&
				bodyPart.bodyParttype==PatientConstants.bptStomach) ||
				(input == KeyCodes.KEY_9 &&
				bodyPart.bodyParttype==PatientConstants.bptHeart)
				)
			{
			information += bodyPart.GetInformation(spacer);
			}

		}

		if (input == KeyCodes.KEY_TICK||
			input == KeyCodes.KEY_2)
		{
			information += "PLAYER:" + Environment.NewLine + Environment.NewLine;
			information += player.GetInformation(spacer);
			information += "Player Position: "+player.spacex+","+
					player.spacey+" - "+GetSpaceDescription(player.spacex,player.spacey)+
					Environment.NewLine;
			information += "Player Facing: "+player.targetx+","+player.targety+
					" - "+ GetSpaceDescription(player.targetx,player.targety);
			information += Environment.NewLine + Environment.NewLine;
		}

		return information;
	}

	internal string  GetTurnInfo()
	{
		string information = "";
		information += lastPlayerActionStatus + Environment.NewLine+Environment.NewLine;
		information += $"Game Turn:          {gameTurn}" +Environment.NewLine;
		information += "Player Position:    "+player.spacex+","+
					player.spacey+ Environment.NewLine;
		information += "Player Facing:      "+player.targetx+","+player.targety+
					" - " + GetSpaceDescriptionShort(player.targetx, player.targety);
		information += "Treatment:          " + player.targetx + "," + player.targety +
					" - " + GetSpaceDescriptionTopTreatment(player.targetx, player.targety);
		if (player.holding.Count > 0)
		{
			Treatment treatment = player.holding[0];
			information += "Player Holding:     "+treatment.GetInformationShort("");
		}
		//information += Environment.NewLine;

		return information;

	}

	// change all the values at the end of a turn
	// the first turn is fed with the initial values
	// a turn only occurs after a certain action
	// in this case, when a player places something

	// GVCE - Game Value Change Engine

	void GameValueChangeEngine()
	{
		/* Treatment Holders affects Treatment */
		
		// change the values of treatmentholders
		foreach (TreatmentHolder treatmentHolder in treatmentHolders)
		{
			// sink?

			// microwave?

			// Recharge Time Left
			// Effective Time Left

		};



		/* Chair affects Player */
		// Exhaustion
		

		/* Patient-BodyPart-Treament affects BodyPart */
		
		foreach (BodyPart bodyPart in patient.bodyParts)
		{
			// assume only one treatment per bodypart?
			if (bodyPart.holding.Count > 0)
			{
				Treatment treatment = bodyPart.holding[0];
				TreatmentType treatmentType = treatment.treatmentType;
				InjuryType injuryType = bodyPart.injuryType;
			}
		}

		// Tourniquet

		/* Patient-BodyPart-Treament affects Treatment */
		foreach (BodyPart bodyPart in patient.bodyParts)
		{
			// assume only one treatment per bodypart?
			if (bodyPart.holding.Count > 0)
			{
				Treatment treatment = bodyPart.holding[0];
				TreatmentType treatmentType = treatment.treatmentType;
				InjuryType injuryType = bodyPart.injuryType;
			}
		}


		/* Patient-BodyPart affects Patient */
		
		foreach (BodyPart bodyPart in patient.bodyParts)
		{
			// assume only one treatment per bodypart?
			if (bodyPart.holding.Count > 0)
			{
				Treatment treatment = bodyPart.holding[0];
				TreatmentType treatmentType = treatment.treatmentType;
				InjuryType injuryType = bodyPart.injuryType;
			}
		}

		/* Patient-BodyPart affects BodyPart */
		
		foreach (BodyPart bodyPart in patient.bodyParts)
		{
			// assume only one treatment per bodypart?
			if (bodyPart.holding.Count > 0)
			{
				Treatment treatment = bodyPart.holding[0];
				TreatmentType treatmentType = treatment.treatmentType;
				InjuryType injuryType = bodyPart.injuryType;
			}
		}
		// We want impact of this to start next turn so treatment has a chance to work
		// at least once

		// Start Bleeding
		// Start being Infected

		/* Patient-BodyPart-Treatment affects Patient */
		
		foreach (BodyPart bodyPart in patient.bodyParts)
		{
			// assume only one treatment per bodypart?
			if (bodyPart.holding.Count > 0)
			{
				Treatment treatment = bodyPart.holding[0];
				TreatmentType treatmentType = treatment.treatmentType;
				InjuryType injuryType = bodyPart.injuryType;
			}
		}

		// Defib 

		/* Patient affects Patient */

		// Heart Attack 
		// Blood Pressure to 0
		// Heart Rate to 0

		// Blood Pressure reduces Brain Oxygen


		/* Player affects Player  */
		// Exhaustion

		/* Patient affects Game */
		// Brain Function 0? Dead
		if (patient.brainFunction == 0)
		{
			gameOver = true;
		}

		// has the end of level or game conditions been met?
		if (!gameOver && countingTurn)
		{
			gameTurn++;
		}
	}

	void GameReport()
	{
		// show the results
		Console.WriteLine("");
		Console.WriteLine("");
		Console.WriteLine("GAME OVER");
	}

}







