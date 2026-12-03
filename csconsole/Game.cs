// File: 	Game.cs
// Author: 	Mark Osborne
using System;
using System.Reflection.Metadata;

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

    internal DateTime startTime = DateTime.Now;
	internal int timeElapsed = 0 ; 

	internal bool showHints = false;

	internal bool gameOver = false;

	internal UIScreen uiscreen ;

	internal Screen screen;

	internal Board board;

	internal int currentLevel = level1;
	
	int input;
	int lastInput;


	internal Player player = new();
	internal Patient patient = new();
	internal List<TreatmentType> treatmentTypes = [];
	internal List<Treatment> treatments = [];
	internal List<TreatmentHolder> treatmentHolders =  [];
	internal Chair chair = new();
	
	internal string debugMsg = "" ;

	internal Game()
	{
		// maybe have a save structure to remember details like this
		showHints = true;
		uiscreen = new UIScreen(true);
		screen = new Screen(uiscreen.isProtoType, this);
		board = new Board();

		InitPatientHealth();






		// Add TreatmentHolders
		// depending on level
		TreatmentHolder bench = new TreatmentHolder(TreatmentConstants.thtBench);
		treatmentHolders.Add(bench);

		treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtMicrowave));
		treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtSink));
		treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtTreatment1));
		treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtTreatment2));
		treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtTreatment3));
		treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtTreatment4));

		if (currentLevel == level1)
		{
			treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtTourniquet));
			treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtBandage));
			treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtGauze));			

			// Add Treatments to bench
			bench.holding.Add(new Treatment(TreatmentConstants.ttTourniquet));
			bench.holding.Add(new Treatment(TreatmentConstants.ttBandage));
			bench.holding.Add(new Treatment(TreatmentConstants.ttBandage));
			bench.holding.Add(new Treatment(TreatmentConstants.ttBandage));
			bench.holding.Add(new Treatment(TreatmentConstants.ttBandage));
			bench.holding.Add(new Treatment(TreatmentConstants.ttGauze));
			bench.holding.Add(new Treatment(TreatmentConstants.ttDefib));


		}
		if (currentLevel == level2)
		{
			treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtAntiseptic));
			treatmentHolders.Add(new TreatmentHolder(TreatmentConstants.thtAntibiotics));
		}



	}

	internal void GameLoop(){
		while (!gameOver)
		{
			screen.DrawScreen();
			lastInput = input;
			input = GetInput();
			ProcessPlayer();
			ProcessGame();			
		}
	}

	// update values, etc.
	internal void ProcessGame() {
		// will update game.player from copy of board
		if ((player.spacex == ChairConstants.spChairx) && (player.spacey== ChairConstants.spChairy)) {
			player.isSitting = true;
		}
	}

	internal void ProcessAction() {
	// base action on contents of facing square and currently holding

	}

	// move or process action
	internal void ProcessPlayer(){
		if (input != noInput) {
			if (input == doAction) {
				ProcessAction();
			}
			else
			{
				// get possible move
				bool mightmove  = false;
				int possiblex  = 0;
				int possibley  = 0;
				
				switch(input)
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

				if (mightmove){
					// check if legal
					if (board.bspaces[player.spacex+possiblex,player.spacey+possibley].spaceType== BoardConstants.stempty) {
						player.spacex += possiblex;
						player.spacey += possibley;

					}
				}
				// change facing anyway				
				player.targetx = player.spacex+possiblex;
				player.targety = player.spacey+possibley;
			}

		}

	}





	internal int GetInput() {
		// allow UI input for mobile devices later

		
		ConsoleKeyInfo thisKey = Console.ReadKey(intercept:false);
		int thisInput = (int)thisKey.Key;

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

		};
		return thisInput;
	}

	// set initial health of patient and body parts
	void 	InitPatientHealth(){

	}


}







