// File: 	TreatmentHolder.cs
// Author: 	Mark Osborne

using static beyondthehit.TreatmentHolderPosition;
namespace beyondthehit;

internal enum TreatmentHolderTypeType
{
    None,
    Bench,
    Microwave,
    Sink,
    Treatment1,
    Treatment2,
    Treatment3,
    Treatment4
}

internal static class TreatmentHolderPosition
{

    // TreatmentHolder positions
    internal static int Sinkx => 1;
    internal static int Sinky => 3;
    internal static int Benchx => 1;
    internal static int Benchy => 4;
    internal static int Microwavex => 1;
    internal static int Microwavey => 5;
    internal static int Treatment1x => 9;
    internal static int Treatment1y => 3;
    internal static int Treatment2x => 9;
    internal static int Treatment2y => 4;
    internal static int Treatment3x => 9;
    internal static int Treatment3y => 5;
    internal static int Treatment4x => 9;
    internal static int Treatment4y => 6;

}



internal class TreatmentHolder
{
    /* Treatment Holders 
		- receive/provide treatments
		- don't move
		- includes body parts and sink,etc.
	*/

    internal BoardSpace space = new();
    internal TreatmentHolderTypeType TreatmentHolderType = TreatmentHolderTypeType.None;
    internal int startx;
    internal int starty;
    internal string title = "INVALID";
    internal string description = "INVALID";
    internal string putAdjective = " on ";
    internal bool isEmpty;
    internal List<Treatment> holding = [];
    internal int holdingCapacity;
	internal int maxExhaustion = 10000;
	internal int exhaustsBy  = 0;
    internal double timeLeft = 0;    // time before item becomes clean, soaked, etc.
    internal double replaceTime = 5;  // time for item to be sterilised, clean, soaked, etc.
                                      // which treatmentTypes the TreatmentHolder holds
    internal List<TreatmentType> holds = [];

    // do as functions, isholding, right type, etc.
    // canGive as integer
    // canReceive as integer


    internal TreatmentHolder(TreatmentHolderTypeType treatmentHolderType)
    {

        if (treatmentHolderType == TreatmentHolderTypeType.Bench)
        {
            TreatmentHolderType = TreatmentHolderTypeType.Bench;
            title = "Bench";
            description = "Store treatments here";
            space.spaceType = SpaceType.Bench;
            space.character = BoardCharacter.Bench;
            startx = TreatmentHolderPosition.Benchx;
            starty = TreatmentHolderPosition.Benchy;
            isEmpty = true;

            // put the treatments that this treatmentholder can carry
            // we can still put multiple treatments on the bench at the start
            // we just can't put them back on a non-empty bench
            holdingCapacity = 1;


            // Add TreatmentTypes
            holds.Add(new TreatmentType(TreatmentTypeType.Defibrillator));


        }
        else if (treatmentHolderType == TreatmentHolderTypeType.Microwave)
        {
            TreatmentHolderType = TreatmentHolderTypeType.Microwave;
            title = "Microwave";
            description = "Disinfect gauze and bandages";
            putAdjective = " in ";
            space.spaceType = SpaceType.Microwave;
            space.character = BoardCharacter.Microwave;
            startx = TreatmentHolderPosition.Microwavex;
            starty = TreatmentHolderPosition.Microwavey;
            isEmpty = true;
            holdingCapacity = 1;

            // put the treatments that this treatmentholder can carry
            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));

        }
        else if (treatmentHolderType == TreatmentHolderTypeType.Sink)
        {
            TreatmentHolderType = TreatmentHolderTypeType.Sink;
            title = "Sink";
            description = "Clean Gauze and Bandages here";
            putAdjective = " in ";
            space.spaceType = SpaceType.Sink;
            space.character = BoardCharacter.Sink;
            startx = TreatmentHolderPosition.Sinkx;
            starty = TreatmentHolderPosition.Sinky;
            isEmpty = true;
            holdingCapacity = 1;
			maxExhaustion = 15;
			exhaustsBy = 1; // for washing the bandage

            // put the treatments that this treatmentholder can carry

            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));

        }
        else if (treatmentHolderType == TreatmentHolderTypeType.Treatment1)
        {
            TreatmentHolderType = TreatmentHolderTypeType.Treatment1;
            title = "Treatment1";
            description = "Holder for treatment";
            space.spaceType = SpaceType.Treatment1;
            space.character = BoardCharacter.Treatment1;
            startx = TreatmentHolderPosition.Treatment1x;
            starty = TreatmentHolderPosition.Treatment1y;
            isEmpty = true;
            holdingCapacity = 1;

            // put the treatments that this treatmentholder can carry

            holds.Add(new TreatmentType(TreatmentTypeType.Tourniquet));
            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));
            holds.Add(new TreatmentType(TreatmentTypeType.Antiseptic));
            holds.Add(new TreatmentType(TreatmentTypeType.Antibiotic));
            holds.Add(new TreatmentType(TreatmentTypeType.Defibrillator));



        }
        else if (treatmentHolderType == TreatmentHolderTypeType.Treatment2)
        {
            TreatmentHolderType = TreatmentHolderTypeType.Treatment2;
            title = "Treatment2";
            description = "Holder for treatment";
            space.spaceType = SpaceType.Treatment2;
            space.character = BoardCharacter.Treatment2;
            startx = TreatmentHolderPosition.Treatment2x;
            starty = TreatmentHolderPosition.Treatment2y;
            isEmpty = true;
            holdingCapacity = 1;

            // put the treatments that this treatmentholder can carry

            holds.Add(new TreatmentType(TreatmentTypeType.Tourniquet));
            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));
            holds.Add(new TreatmentType(TreatmentTypeType.Antiseptic));
            holds.Add(new TreatmentType(TreatmentTypeType.Antibiotic));
            holds.Add(new TreatmentType(TreatmentTypeType.Defibrillator));

        }
        else if (treatmentHolderType == TreatmentHolderTypeType.Treatment3)
        {
            TreatmentHolderType = TreatmentHolderTypeType.Treatment3;
            title = "Treatment3";
            description = "Holder for treatment";
            space.spaceType = SpaceType.Treatment3;
            space.character = BoardCharacter.Treatment3;
            startx = TreatmentHolderPosition.Treatment3x;
            starty = TreatmentHolderPosition.Treatment3y;
            isEmpty = true;
            holdingCapacity = 1;


            // put the treatments that this treatmentholder can carry

            holds.Add(new TreatmentType(TreatmentTypeType.Tourniquet));
            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));
            holds.Add(new TreatmentType(TreatmentTypeType.Antiseptic));
            holds.Add(new TreatmentType(TreatmentTypeType.Antibiotic));
            holds.Add(new TreatmentType(TreatmentTypeType.Defibrillator));


        }
        else if (treatmentHolderType == TreatmentHolderTypeType.Treatment4)
        {
            TreatmentHolderType = TreatmentHolderTypeType.Treatment4;
            title = "Treatment4";
            description = "Holder for treatment";
            space.spaceType = SpaceType.Treatment4;
            space.character = BoardCharacter.Treatment4;
            startx = TreatmentHolderPosition.Treatment4x;
            starty = TreatmentHolderPosition.Treatment4y;
            isEmpty = true;
            holdingCapacity = 1;

            // put the treatments that this treatmentholder can carry

            holds.Add(new TreatmentType(TreatmentTypeType.Tourniquet));
            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));
            holds.Add(new TreatmentType(TreatmentTypeType.Antiseptic));
            holds.Add(new TreatmentType(TreatmentTypeType.Antibiotic));
            holds.Add(new TreatmentType(TreatmentTypeType.Defibrillator));

        }
    }

    internal string GetInformation()
    {

        string information = title + " (" + space.character +
                ") " + description + Environment.NewLine;
        return information;
    }





}
