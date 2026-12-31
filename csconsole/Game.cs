// File: 	Game.cs
// Author: 	Mark Osborne
using static beyondthehit.KeyCodes;

namespace beyondthehit;

internal static class PlayerInput
{
    internal static int NoInput => 1;
    internal static int MoveUp => 2;
    internal static int MoveDown => 3;
    internal static int MoveLeft => 4;
    internal static int MoveRight => 5;
    internal static int DoAction => 6;
}

enum GameLevel
{
    Level1,
    Level2
}

static class GameConstants
{
    // Note: Limit changed for ability to test.
    internal static int Level1Turns = 10000;
    //internal static int Level1Turns = 20;
    internal static int Level2Turns = 10000;
    //internal static int Level2Turns = 20;
}

internal class Game
{

    bool countingTurn = false;
    DateTime startTime = DateTime.Now;
    double timeElapsed = 0;

    bool showHints = false;

    bool gameOver = false;

    internal bool showHelp = false;
    internal bool showBoard = false;

    UIScreen uiscreen;

    Screen screen;

    internal Board board;

    GameLevel currentLevel = GameLevel.Level1;

    int input;
    int lastInput;

    // turn-based game info
    int gameTurn = 1;

    string lastPlayerActionStatus = "";


    internal Player player = new();
    internal Patient patient = new();



    List<Treatment> treatments = [];
    internal List<TreatmentHolder> treatmentHolders = [];
    internal Chair chair = new();

    string debugMsg = "";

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
        TreatmentHolder bench = new(TreatmentHolderTypeType.Bench);
        treatmentHolders.Add(bench);

        treatmentHolders.Add(new(TreatmentHolderTypeType.Microwave));
        treatmentHolders.Add(new(TreatmentHolderTypeType.Sink));
        treatmentHolders.Add(new(TreatmentHolderTypeType.Treatment1));
        treatmentHolders.Add(new(TreatmentHolderTypeType.Treatment2));
        treatmentHolders.Add(new(TreatmentHolderTypeType.Treatment3));
        treatmentHolders.Add(new(TreatmentHolderTypeType.Treatment4));

        InitTreatmentPlacement();
    }

    internal void GameLoop()
    {
        while (!gameOver)
        {
            countingTurn = false;
            screen.DrawScreen();
            UpdateLastGameObjects();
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

    // Update the last version of objects we want to use for reporting
    void UpdateLastGameObjects()
    {
        // Player
        player.UpdateLast();

        // Patient
        patient.UpdateLast();

        // BodyParts
        foreach (BodyPart bodyPart in patient.bodyParts)
        {
            bodyPart.UpdateLast();
        }

        // Treatments
        foreach (Treatment treatment in treatments)
        {
            treatment.UpdateLast();
        }

    }

    // update values, etc. after screen draw, input, player move/action
    internal void ProcessGameInput()
    {
        // check for game function key presses 
        // space/enter action handled in ProcessAction
        if (input == KeyCodes.KEY_DIVIDE || input == KeyCodes.KEY_QMARK)
        {
            showHelp = true;
        }
        else if (input == KeyCodes.KEY_H)
        {
            showBoard = true;
        }
    }

    // base player's action on contents of facing square and item currently held
    internal void ProcessPlayerAction()
    {
        // if you a holding a treatment, then apply the item to the facing space
        // are they at their limit?
        // can they accept this type?

        // PUTTING TREATMENT

        Treatment treatment;
        if (player.holding.Count > 0)
        {
            // assume player only holds one treatment
            treatment = player.holding[^1];
            lastPlayerActionStatus = "You can't put the " + treatment.treatmentType.Title + " there.";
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
                            if (treatmentType.TreatmentTypeType == treatment.treatmentType.TreatmentTypeType)
                            {
                                canAccept = true;
                            }
                        }
                        if (canAccept)
                        {
                            // check player exhaustion
                            if (player.exhaustion <= treatmentHolder.maxExhaustion)
                            {
                                player.holding.Remove(treatment);
                                treatmentHolder.holding.Add(treatment);
                                lastPlayerActionStatus = treatment.treatmentType.Title +
                                " put" + treatmentHolder.putAdjective + treatmentHolder.title;
                                countingTurn = true;
                                player.exhaustion += treatmentHolder.exhaustsBy;
                            }
                            else
                            {
                                lastPlayerActionStatus = "You are too exhausted." +
                                " Sit down and wait to get your exhaustion under " +
                                $"{treatmentHolder.maxExhaustion + 1}.";
                            }
                        }
                        else
                        {
                            lastPlayerActionStatus = "You can't put a " +
                            treatment.treatmentType.Title + " there.";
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
                            if (treatmentType.TreatmentTypeType ==
                                treatment.treatmentType.TreatmentTypeType)
                            {
                                canAccept = true;
                            }
                        }
                        if (canAccept)
                        {
                            // check player exhaustion
                            if (player.exhaustion <= treatment.treatmentType.MaxExhaustion)
                            {
                                player.holding.Remove(treatment);
                                bodyPart.holding.Add(treatment);
                                countingTurn = true;
                                // TODO: fix adjectives based on treatmentholder?
                                lastPlayerActionStatus = treatment.treatmentType.Title +
                                " put on " + bodyPart.title;
                                player.exhaustion += treatment.treatmentType.ExhaustsBy;
                            }
                            else
                            {
                                lastPlayerActionStatus = "You are too exhausted." +
                                " Sit down and wait to get your exhaustion under" +
                                $" {treatment.treatmentType.MaxExhaustion + 1}.";
                            }
                        }
                        else
                        {
                            lastPlayerActionStatus = "You can't put a " +
                            treatment.treatmentType.Title + " there.";
                        }
                    }
                    else
                    {
                        lastPlayerActionStatus = "You can't put more treatments there.";
                    }
                }
            }

        }

        // PICKING UP TREATMENT

        else    // if you are not holding an item, then act on the item you are facing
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
                        if (treatmentHolder.holding.Count > 0)
                        {
                            treatment = treatmentHolder.holding[^1];
                            treatmentHolder.holding.Remove(treatment);
                            player.holding.Add(treatment);
                            lastPlayerActionStatus = "Picked up " +
                            treatment.treatmentType.Title + " from " + treatmentHolder.title;
                        }
                    }
                }

                foreach (BodyPart bodyPart in patient.bodyParts)
                {
                    if ((bodyPart.startx == player.targetx) && (bodyPart.starty == player.targety))
                    {
                        // does target have any items?
                        if (bodyPart.holding.Count > 0)
                        {
                            treatment = bodyPart.holding[^1];
                            bodyPart.holding.Remove(treatment);
                            player.holding.Add(treatment);
                            lastPlayerActionStatus = "Removed " + treatment.treatmentType.Title +
                            " from " + bodyPart.title;
                        }
                    }
                }
            }

        }

    }

    // move or process action
    internal void ProcessPlayerInput()
    {
        if (input != PlayerInput.NoInput)
        {
            if (input == PlayerInput.DoAction)
            {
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
                bool mightmove = false;
                int possiblex = 0;
                int possibley = 0;

                if (input == PlayerInput.MoveUp)
                {
                    possiblex = 0;
                    possibley = -1;
                    mightmove = true;
                }
                else if (input == PlayerInput.MoveDown)
                {
                    possiblex = 0;
                    possibley = 1;
                    mightmove = true;
                }
                else if (input == PlayerInput.MoveLeft)
                {
                    possiblex = -1;
                    possibley = 0;
                    mightmove = true;
                }
                else if (input == PlayerInput.MoveRight)
                {
                    possiblex = 1;
                    possibley = 0;
                    mightmove = true;
                }

                if (mightmove)
                {
                    // update lastSpacex even if no move to show when stationary, 
                    // like a pad of paper
                    player.lastSpacex = player.spacex;
                    player.lastSpacey = player.spacey;

                    // check if legal
                    if (board.bspaces[player.spacex + possiblex,
                      player.spacey + possibley].spaceType == SpaceType.Empty)
                    {
                        player.spacex += possiblex;
                        player.spacey += possibley;

                    }
                    else // target space not empty
                    {

                        // we can factor the functionality out later

                        // Cycle the treatments
                        // Only do this if you didn't move or change direction from last time 
                        bool moved = (player.spacex != player.lastSpacex) ||
                            (player.spacey != player.lastSpacey);

                        // get the target space
                        int targetx = player.spacex + possiblex;
                        int targety = player.spacey + possibley;

                        // next player char
                        string nextPlayerChar = "";
                        if (player.spacex < targetx)
                        {
                            nextPlayerChar = PlayerCharacter.PlayerRight;
                        }
                        if (player.spacex > targetx)
                        {
                            nextPlayerChar = PlayerCharacter.PlayerLeft;
                        }
                        if (player.spacey < targety)
                        {
                            nextPlayerChar = PlayerCharacter.PlayerDown;
                        }
                        if (player.spacey > targety)
                        {
                            nextPlayerChar = PlayerCharacter.PlayerUp;
                        }
                        bool rotated = (nextPlayerChar != player.playerChar);

                        if (!moved && !rotated)
                        {
                            // if facing a space holding multiple items, rotate the items
                            // currently no function for "What is at this space?"

                            // if treatment holder or body part, check for holding
                            // if more than one holding, remove the bottom and add to the top
                            foreach (TreatmentHolder treatmentHolder in treatmentHolders)
                            {
                                if ((treatmentHolder.startx == targetx) &&
                                    (treatmentHolder.starty == targety))
                                {
                                    if (treatmentHolder.holding.Count > 1)
                                    {
                                        Treatment treatment = treatmentHolder.holding[^1];
                                        treatmentHolder.holding.Remove(treatment);
                                        treatmentHolder.holding.Insert(0, treatment);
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
                                        bodyPart.holding.Insert(0, treatment);
                                    }
                                }
                            }

                        }

                    }

                    // change facing only if trying to move, even if not going to move
                    player.targetx = player.spacex + possiblex;
                    player.targety = player.spacey + possibley;

                }

                // select player character based on facing direction
                if (player.spacex < player.targetx)
                {
                    player.playerChar = PlayerCharacter.PlayerRight;
                }
                if (player.spacex > player.targetx)
                {
                    player.playerChar = PlayerCharacter.PlayerLeft;
                }
                if (player.spacey < player.targety)
                {
                    player.playerChar = PlayerCharacter.PlayerDown;
                }
                if (player.spacey > player.targety)
                {
                    player.playerChar = PlayerCharacter.PlayerUp;
                }

                // handle player on chair space (face right, isSitting)
                if ((player.spacex == ChairConstants.Chairx) &&
                    (player.spacey == ChairConstants.Chairy))
                {
                    player.isSitting = true;
                    player.playerChar = PlayerCharacter.PlayerRight;
                    player.targetx = player.spacex + 1;
                    player.targety = player.spacey + 0;
                }
                else
                {
                    player.isSitting = false;
                }

            }

        }

    }





    internal int GetInput()
    {
        // allow UI input for mobile devices later

        ConsoleKeyInfo thisKey = Console.ReadKey(intercept: true);
        int thisInput = (int)thisKey.KeyChar;
        if (thisInput == 0) thisInput = (int)thisKey.Key;

        // exit app
        if (thisInput == KeyCodes.KEY_Q)
        {
            // TODO Provide an option?
            Environment.Exit(0);
        }

        if (thisInput == KeyCodes.KEY_A || thisInput == KeyCodes.KEY_LEFT)
        {
            thisInput = PlayerInput.MoveLeft;
        }
        else if (thisInput == KeyCodes.KEY_D || thisInput == KeyCodes.KEY_RIGHT)
        {
            thisInput = PlayerInput.MoveRight;
        }
        else if (thisInput == KeyCodes.KEY_S || thisInput == KeyCodes.KEY_DOWN)
        {
            thisInput = PlayerInput.MoveDown;
        }
        else if (thisInput == KeyCodes.KEY_W || thisInput == KeyCodes.KEY_UP)
        {
            thisInput = PlayerInput.MoveUp;
        }
        else if (thisInput == KeyCodes.KEY_SPACE || thisInput == KeyCodes.KEY_ENTER)
        {
            thisInput = PlayerInput.DoAction;
        }
        return thisInput;
    }

    // set initial health of patient and body parts
    void InitPatientHealth()
    {

    }

    void InitTreatmentPlacement()
    {
        if (currentLevel == GameLevel.Level1)
        {
            // Available level 1
            // Tourniquet
            // Bandage
            // Gauze			

            TreatmentHolder bench = FindTreatmentHolder(TreatmentHolderTypeType.Bench);

            // Add Treatments to bench / game list
            Treatment newTreatment = new(TreatmentTypeType.Tourniquet);
            bench.holding.Add(newTreatment);
            treatments.Add(newTreatment);

            newTreatment = new(TreatmentTypeType.Bandage);
            bench.holding.Add(newTreatment);
            treatments.Add(newTreatment);

            newTreatment = new(TreatmentTypeType.Bandage);
            bench.holding.Add(newTreatment);
            treatments.Add(newTreatment);

            newTreatment = new(TreatmentTypeType.Bandage);
            bench.holding.Add(newTreatment);
            treatments.Add(newTreatment);

            newTreatment = new(TreatmentTypeType.Bandage);
            bench.holding.Add(newTreatment);
            treatments.Add(newTreatment);

            newTreatment = new(TreatmentTypeType.Gauze);
            bench.holding.Add(newTreatment);
            treatments.Add(newTreatment);

            newTreatment = new(TreatmentTypeType.Defibrillator);
            bench.holding.Add(newTreatment);
            treatments.Add(newTreatment);

            bench.isEmpty = false;


        }
        if (currentLevel == GameLevel.Level2)
        {
            // Available level 2
            // Antiseptic
            // Antibiotics
            // no Tourniquet, Defibrillator
        }

    }

    internal TreatmentHolder FindTreatmentHolder(TreatmentHolderTypeType treatmentHolderType)
    {
        TreatmentHolder result = new(TreatmentHolderTypeType.None);

        foreach (TreatmentHolder treatmentHolder in treatmentHolders)
        {
            if (treatmentHolder.TreatmentHolderType == treatmentHolderType)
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
        foreach (TreatmentHolder treatmentHolder in treatmentHolders)
        {
            if (treatmentHolder.startx == x &&
                treatmentHolder.starty == y)
            {
                if (treatmentHolder.holding.Count > 0)
                {
                    Treatment treatment = treatmentHolder.holding[^1];
                    desc += Environment.NewLine + treatment.GetInformation("    ");
                    // when more than one treatment, display short version of rest
                    if (treatmentHolder.holding.Count > 1)
                    {
                        for (int i = treatmentHolder.holding.Count - 2; i >= 0; i--)
                        {
                            treatment = treatmentHolder.holding[i];
                            desc += Environment.NewLine + treatment.GetInformationShort("    ");
                        }
                    }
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
                    desc += Environment.NewLine + treatment.GetInformation("    ");
                    // when more than one treatment, display short version of rest
                    if (bodyPart.holding.Count > 1)
                    {
                        for (int i = bodyPart.holding.Count - 2; i >= 0; i--)
                        {
                            treatment = bodyPart.holding[i];
                            desc += Environment.NewLine + treatment.GetInformationShort("    ");
                        }
                    }
                }
            }
        }

        if (desc.Length == 0)
        {
            desc = " - Nothing";
        }
        return desc;
    }



    /*     string GetSpaceDescriptionShort(int x, int y)
        {
            string desc = "";

            // check if chair
            if (chair.startx == x && chair.starty == y)
            {
                desc = chair.title + Environment.NewLine;
            }

            // check if treatmentholder here
            foreach (TreatmentHolder treatmentHolder in treatmentHolders)
            {
                if (treatmentHolder.startx == x &&
                    treatmentHolder.starty == y)
                {
                    desc += treatmentHolder.GetInformation();
                }
            }

            // check if bodypart here
            foreach (BodyPart bodyPart in patient.bodyParts)
            {
                if (bodyPart.startx == x &&
                    bodyPart.starty == y)
                {
                    desc = desc + bodyPart.space.description + Environment.NewLine;
                }
            }

            // check board space
            if (desc.Length == 0)
            {
                desc = board.bspaces[x, y].description + Environment.NewLine;
            }

            return desc;
        }
     */

    string GetSpaceDescription(int x, int y)
    {
        string desc = "";

        // check if chair
        if (chair.startx == x && chair.starty == y)
        {
            desc = chair.title;
        }

        // check if treatmentholder here
        foreach (TreatmentHolder treatmentHolder in treatmentHolders)
        {
            if (treatmentHolder.startx == x &&
                treatmentHolder.starty == y)
            {
                desc += treatmentHolder.GetInformation();
            }
        }

        // check if bodypart here
        foreach (BodyPart bodyPart in patient.bodyParts)
        {
            if (bodyPart.startx == x &&
                bodyPart.starty == y)
            {
                desc += bodyPart.space.description;
            }
        }

        // check board space
        if (desc.Length == 0) desc = board.bspaces[x, y].description;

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
            information += Environment.NewLine + spacer + "BOARD: " + Environment.NewLine;
            information += spacer + spacer + "Chair:             h" + Environment.NewLine;
            information += spacer + spacer + "Invalid Character: ?" + Environment.NewLine;
            information += Environment.NewLine + spacer + "BODY: " + Environment.NewLine;
            information += spacer + spacer + "Head:              @" + Environment.NewLine;
            information += spacer + spacer + "Arm:               -" + Environment.NewLine;
            information += spacer + spacer + "Leg:               / \\" + Environment.NewLine;
            information += spacer + spacer + "Heart:             &" + Environment.NewLine;
            information += spacer + spacer + "Stomach:           o" + Environment.NewLine;
            information += Environment.NewLine + spacer + "TREATMENT HOLDERS: " +
                Environment.NewLine;
            information += spacer + spacer + "Bench:             =" + Environment.NewLine;
            information += spacer + spacer + "Microwave:         m" + Environment.NewLine;
            information += spacer + spacer + "Sink:              s" + Environment.NewLine;
            information += spacer + spacer + "Treatment Area:    1 2 3 4" + Environment.NewLine;
            information += Environment.NewLine + spacer + "TREATMENTS: " +
                Environment.NewLine + Environment.NewLine;
            information += spacer + spacer + "Bandage:           B" + Environment.NewLine;
            information += spacer + spacer + "Gauze:             G" + Environment.NewLine;
            information += spacer + spacer + "Tourniquet:        T" + Environment.NewLine;
            information += spacer + spacer + "Antibiotics:       A" + Environment.NewLine;
            information += spacer + spacer + "Antiseptic:        S" + Environment.NewLine;
            information += spacer + spacer + "Defib:             D" + Environment.NewLine;
            information += Environment.NewLine + spacer + "PLAYER: " + Environment.NewLine +
                Environment.NewLine;
            information += spacer + spacer + "Player:            < > ^ v" + Environment.NewLine;
            information += Environment.NewLine + Environment.NewLine;

        }
        if (input == KeyCodes.KEY_TICK ||
            input == KeyCodes.KEY_1)
        {
            information += "GAME INFORMATION:" + Environment.NewLine + Environment.NewLine;
            information += "Debug Message: " + debugMsg + Environment.NewLine;
            information += "Time elapsed: " + timeElapsed + Environment.NewLine;
            information += "Current Level: " + currentLevel.ToString() + Environment.NewLine;
            information += "Start Time: " + startTime.ToString() + Environment.NewLine;
            information += "Show Hints: " + showHints.ToString() + Environment.NewLine;
            information += Environment.NewLine;

        }

        if (input == KeyCodes.KEY_TICK ||
            input == KeyCodes.KEY_0)
        {
            information += "TREATMENT HOLDERS:" + Environment.NewLine + Environment.NewLine;
            foreach (TreatmentHolder treatmentHolder in treatmentHolders)
            {
                information += treatmentHolder.GetInformation();

                foreach (Treatment treatment in treatmentHolder.holding)
                {
                    information += Environment.NewLine + treatment.GetInformation(spacer);
                }
                information += Environment.NewLine;
            }
            information += Environment.NewLine;

        }
        if (input == KeyCodes.KEY_TICK ||
            input == KeyCodes.KEY_3)
        {
            information += "PATIENT:" + Environment.NewLine + Environment.NewLine;
            information += patient.GetInformation(currentLevel);
            information += Environment.NewLine;
        }


        if (input == KeyCodes.KEY_TICK ||
            input == KeyCodes.KEY_4 ||
            input == KeyCodes.KEY_5 ||
            input == KeyCodes.KEY_6 ||
            input == KeyCodes.KEY_7 ||
            input == KeyCodes.KEY_8 ||
            input == KeyCodes.KEY_9)
        {
            information += "BODY PART:" + Environment.NewLine + Environment.NewLine;
        }

        foreach (BodyPart bodyPart in patient.bodyParts)
        {
            if (input == KeyCodes.KEY_TICK ||
                (input == KeyCodes.KEY_4 &&
                bodyPart.bodyPartType == BodyPartType.ArmLeft) ||
                (input == KeyCodes.KEY_5 &&
                bodyPart.bodyPartType == BodyPartType.ArmRight) ||
                (input == KeyCodes.KEY_6 &&
                bodyPart.bodyPartType == BodyPartType.LegLeft) ||
                (input == KeyCodes.KEY_7 &&
                bodyPart.bodyPartType == BodyPartType.LegRight) ||
                (input == KeyCodes.KEY_8 &&
                bodyPart.bodyPartType == BodyPartType.Stomach) ||
                (input == KeyCodes.KEY_9 &&
                bodyPart.bodyPartType == BodyPartType.Heart)
                )
            {
                information += bodyPart.GetInformation(spacer, currentLevel);
            }
        }

        /*         // Need an extra line here for layout
                if (input == KeyCodes.KEY_TICK ||
                    input == KeyCodes.KEY_4 ||
                    input == KeyCodes.KEY_5 ||
                    input == KeyCodes.KEY_6 ||
                    input == KeyCodes.KEY_7 ||
                    input == KeyCodes.KEY_8 ||
                    input == KeyCodes.KEY_9)
                {
                    information += Environment.NewLine;
                }
         */
        if (input == KeyCodes.KEY_TICK ||
            input == KeyCodes.KEY_2)
        {
            information += "PLAYER:" + Environment.NewLine + Environment.NewLine;
            information += player.GetInformation(spacer, true);
            information += Environment.NewLine + Environment.NewLine;
        }

        return information;
    }

    string GetPlayerPositionInformation()
    {
        string result = "Player Position:    " + player.spacex + "," +
            player.spacey + " - " + GetSpaceDescription(player.spacex, player.spacey) +
            Environment.NewLine;
        result += "Player Facing:      " + player.targetx + "," + player.targety +
            " - " + GetSpaceDescription(player.targetx, player.targety) +
            Environment.NewLine;
        result += "Treatments Facing:  " + player.targetx + "," + player.targety +
                    GetSpaceDescriptionTopTreatment(player.targetx, player.targety);
        return result;
    }

    internal string GetTurnInfo()
    {
        string information = "";
        if (lastPlayerActionStatus != "")
        {
            information += "STATUS:" + Environment.NewLine;
            if (lastPlayerActionStatus != "")
            {
                information += lastPlayerActionStatus + Environment.NewLine;
            }
            information +=  Environment.NewLine;
            
        }
     
        information += Environment.NewLine + "PLAYER:" + Environment.NewLine;
        information += player.GetInformation("", true) + Environment.NewLine;
        information += Environment.NewLine+"PATIENT:" + Environment.NewLine;
        information += patient.PatientStatus(currentLevel) 
            + Environment.NewLine + Environment.NewLine;
        information += "GAME:" + Environment.NewLine;
        information += $"Game Turn:          {gameTurn}" + Environment.NewLine;
        information += GetPlayerPositionInformation();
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
            // sink or microwave
            // refill over time mechanic
            // "is" is a compile-time check
            if (treatmentHolder.TreatmentHolderType is
                TreatmentHolderTypeType.Sink or TreatmentHolderTypeType.Microwave)
            {
                if (treatmentHolder.holding.Count > 1)
                {
                    Treatment treatment = treatmentHolder.holding[0];
                    if (treatment.effectiveTimeLeft < treatment.treatmentType.EffectiveTime)
                    {
                        treatment.effectiveTimeLeft++;
                    }
                }
            }


            // recharged when ready mechanic
            // TODO: reset recharge time when defib is used
            if (treatmentHolder.TreatmentHolderType is TreatmentHolderTypeType.Bench)
            {
                if (treatmentHolder.holding.Count > 1)
                {
                    Treatment treatment = treatmentHolder.holding[0];

                    // Defibrillator
                    if (treatment.treatmentType.TreatmentTypeType
                        is TreatmentTypeType.Defibrillator)
                    {
                        if (treatment.rechargeTimeLeft > 0)
                        {
                            treatment.rechargeTimeLeft--;
                        }
                        else
                        {
                            treatment.effectiveTimeLeft = treatment.treatmentType.EffectiveTime;
                        }
                    }
                }
            }
        }




        /* Chair affects Player */
        // Exhaustion
        if (player.isSitting && player.exhaustion > 0)
        {
            player.exhaustion--;
        }



        /* Patient-BodyPart-Treatment affects BodyPart */

        foreach (BodyPart bodyPart in patient.bodyParts)
        {
            // assume max one treatment per bodypart
            if (bodyPart.holding.Count > 0)
            {
                Treatment treatment = bodyPart.holding[0];
                TreatmentType treatmentType = treatment.treatmentType;
                InjuryType injuryType = bodyPart.injuryType;
                // Bandage/Gauze
                if (treatment.treatmentType.TreatmentTypeType is
                    TreatmentTypeType.Bandage or TreatmentTypeType.Gauze)
                {
                    // if effective, block bleeding
                    if (treatment.effectiveTimeLeft > 0)
                    {
                        bodyPart.isBleeding = false;
                    }
                }
                // Tourniquet
                if (treatment.treatmentType.TreatmentTypeType is TreatmentTypeType.Tourniquet)
                {
                    // if effective, block bleeding, damage body part
                    if (treatment.effectiveTimeLeft > 0)
                    {
                        bodyPart.isBleeding = false;
                        bodyPart.health -= treatment.treatmentType.BodyPartDamage;
                    }
                }

            }
        }


        /* Patient-BodyPart/Injury affects BodyPart */
        foreach (BodyPart bodyPart in patient.bodyParts)
        {

            
            // Could start bleeding again
            bool doNewBleedCheck = true;
            int bleedingProbability = bodyPart.injuryType.BleedingBaseProbability;

            // assume only one treatment per bodypart
            if (bodyPart.holding.Count > 0)
            {
                Treatment treatment = bodyPart.holding[0];

                if (currentLevel == GameLevel.Level1)
                {
                    if (treatment.treatmentType.BleedStopper)
                    {
                        doNewBleedCheck = false;
                    }
                    else
                    {
                        // bleeding probability affected by effectiveness of treatment
                        bleedingProbability -= treatment.effectiveTimeLeft;
                    }
                }

                // Damage from treatment
                bodyPart.health -= treatment.treatmentType.BodyPartDamage;
            }

            // Start Bleeding?
            if (currentLevel == GameLevel.Level1)
            {
                if (doNewBleedCheck && !bodyPart.isBleeding)
                {
                    // modify change of bleeding based on remaining effectiveness
                    int bleedChance = Helper.Roll100();
                    if (bleedChance <= bleedingProbability)
                    {
                        bodyPart.isBleeding = true;
                    }
                }

                // Damage from injury
                if (bodyPart.isBleeding)
                {
                    bodyPart.health -= bodyPart.injuryType.UntreatedDamage;
                }
            }

            // Start being Infected?

            

            // Check BodyPart alive
            if (bodyPart.health <= 0)
            {
                bodyPart.isAlive = false;
            }

        }

        /* Patient-BodyPart affects Treatment */

        // assume only one treatment per bodypart
        foreach (BodyPart bodyPart in patient.bodyParts)
        {
            if (bodyPart.holding.Count > 0)
            {
                Treatment treatment = bodyPart.holding[0];


                if (currentLevel == GameLevel.Level1)
                {
                    // bleeding ruins the effectiveness of the treatment
                    if (bodyPart.isBleeding)
                    {
                        treatment.effectiveTimeLeft = 0;
                    }
                }
            }
        }


        /* Patient-BodyPart affects Patient */

        if (currentLevel == GameLevel.Level1)
        {
            int numberBleedingParts = 0;

            foreach (BodyPart bodyPart in patient.bodyParts)
            {
                if (bodyPart.isBleeding)
                {
                    numberBleedingParts++;
                }

            }

            // bloodPressure goes down by number of bleeds or up by one
            if (numberBleedingParts > 0)
            {
                patient.bloodPressure -= numberBleedingParts;
            }
            else
            {
                patient.bloodPressure++;
            }
        }

        if (currentLevel == GameLevel.Level2)
        {
            // Sum of infection affects temperature
        }


        /* Patient-BodyPart-Treatment affects Patient */

        foreach (BodyPart bodyPart in patient.bodyParts)
        {
            // assume only one treatment per bodypart?
            if (bodyPart.holding.Count > 0)
            {
                Treatment treatment = bodyPart.holding[0];
                if (currentLevel == GameLevel.Level1)
                {
                    // Defibrillator
                    if (treatment.treatmentType.TreatmentTypeType is TreatmentTypeType.Defibrillator)
                    {
                        // if effective, start heart
                        patient.havingHeartAttack = false;
                        patient.heartRate = PatientConstants.DefaultHeartRate;
                        patient.bloodPressure = PatientConstants.DefaultBloodPressure;
                    }
                }
            }
        }

        /* Patient-BodyPart-Treament affects Treatment */

        foreach (BodyPart bodyPart in patient.bodyParts)
        {
            // assume only one treatment per bodypart?
            if (bodyPart.holding.Count > 0)
            {
                Treatment treatment = bodyPart.holding[0];
                // Treatment in use 
                if (treatment.treatmentType.EffectiveTime > 0 &&
                    treatment.effectiveTimeLeft > 0)
                {
                    treatment.effectiveTimeLeft--;
                }
            }
        }

        /* Patient affects Patient */

        if (currentLevel == GameLevel.Level1)
        {
            // Heart Attack
            int modifyHeartAttackProbability =
                patient.bloodPressure < PatientConstants.LowBloodPressure ?
                PatientConstants.LowBloodPressure - patient.bloodPressure : 0;
            int actualHeartAttackProbability =
                patient.heartAttackProbability + modifyHeartAttackProbability;
            if (Helper.Roll100() <= actualHeartAttackProbability)
            {
                patient.havingHeartAttack = true;
                patient.heartRate = 0;
                patient.bloodPressure = 0;
                lastPlayerActionStatus = "Patient is having a heart attack.";
            }

            // Blood Pressure reduces Brain Oxygen
            if (patient.bloodPressure == 0)
            {
                patient.brainOxygen -= PatientConstants.LoseBrainOxygen;
            }
            else
            {
                patient.brainOxygen++;
            }

            if (patient.brainOxygen < PatientConstants.LackOfOxygen)
            {
                if (patient.brainFunction != BrainFunction.Dead)
                {
                    patient.brainFunction = Patient.GetNextBrainFunction(patient.brainFunction);
                }
            }
        }

        if (currentLevel == GameLevel.Level2)
        {
            // temperature affects brainfunction
        }

        /* Player affects Player  */
        // Exhaustion handled already 

        /* Patient affects Game */
        if (patient.brainFunction == BrainFunction.Dead)
        {
            gameOver = true;
        }

        // has the end of level or game conditions been met?
        if (currentLevel == GameLevel.Level1 && gameTurn == GameConstants.Level1Turns)
        {
            // end game for now
            gameOver = true;
            // TODO set up next level

        }

        if (currentLevel == GameLevel.Level2 && gameTurn == GameConstants.Level2Turns)
        {
            gameOver = true;
        }

        if (!gameOver && countingTurn)
        {
            gameTurn++;
        }
    }


    void GameReport()
    {
        // show the results
        Console.WriteLine("");
        Console.WriteLine("GAME OVER");
        Console.WriteLine("");
        // Number of turns or Turn Info?

        // Player stats
    }


}







