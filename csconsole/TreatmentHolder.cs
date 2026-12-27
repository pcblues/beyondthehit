// File: 	TreatmentHolder.cs
// Author: 	Mark Osborne

namespace beyondthehit;

internal enum TreatmentHolderType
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

internal class TreatmentHolder
{
	/* Treatment Holders 
		- receive/provide treatments
		- don't move
		- includes body parts and sink,etc.
	*/

	internal BoardSpace space = new();
	internal TreatmentHolderType thType = TreatmentHolderType.None;
	internal int startx;
	internal int starty;
	internal string title = "INVALID";
	internal string description = "INVALID";
	internal string putAdjective = " on ";
	internal bool isEmpty;
	internal List<Treatment> holding = [];
	internal int holdingCapacity;
	internal int maxDoctorExhaustion = 10000;
	internal double timeLeft = 0;    // time before item becomes clean, soaked, etc.
	internal double replaceTime = 5;  // time for item to be sterilised, clean, soaked, etc.
	// which treatmentTypes the TreatmentHolder holds
	internal List<TreatmentType>  holds = [];

	// do as functions, isholding, right type, etc.
	// canGive as integer
	// canReceive as integer

	// assume only one of this type?
	internal int totalTreatments = 1000;


	internal TreatmentHolder(TreatmentHolderType treatmentHolderType){

		if (treatmentHolderType == TreatmentHolderType.Bench){
			thType = TreatmentHolderType.Bench;
			title = "Bench";
			description = "Store treatments here";
			space.spaceType = BoardConstants.stbench;
			space.character = BoardConstants.tcbench;
			startx = TreatmentConstants.spBenchx;
			starty = TreatmentConstants.spBenchy;
			isEmpty = true;

			// put the treatments that this treatmentholder can carry
			// we can still put multiple treatments on the bench at the start
			// we just can't put them back on a non-empty bench
			holdingCapacity = 1;


			// Add TreatmentTypes
			holds.Add(new TreatmentType(TreatmentConstants.ttDefib));


		} else if (treatmentHolderType == TreatmentHolderType.Microwave){
			thType = TreatmentHolderType.Microwave;
			title = "Microwave";
			description = "Disinfect gauze and bandages";
			putAdjective = " in ";
			space.spaceType = BoardConstants.stmicrowave;
			space.character = BoardConstants.tcmicrowave;
			startx = TreatmentConstants.spMicrowavex;
			starty = TreatmentConstants.spMicrowavey;
			isEmpty = true;
			holdingCapacity = 1;

			// put the treatments that this treatmentholder can carry
			holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
			holds.Add(new TreatmentType(TreatmentConstants.ttGauze));

		} else if (treatmentHolderType == TreatmentHolderType.Sink){
			thType = TreatmentHolderType.Sink;
			title = "Sink";
			description = "Clean Gauze and Bandages here";
			putAdjective = " in ";
			space.spaceType = BoardConstants.stsink;
			space.character = BoardConstants.tcsink;
			startx = TreatmentConstants.spSinkx;
			starty = TreatmentConstants.spSinky;
			isEmpty = true;
			holdingCapacity = 1;
			maxDoctorExhaustion = 15;

			// put the treatments that this treatmentholder can carry

			holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
			holds.Add(new TreatmentType(TreatmentConstants.ttGauze));

		} else if (treatmentHolderType == TreatmentHolderType.Treatment1){
			thType = TreatmentHolderType.Treatment1;
			title = "Treatment1";
			description = "Holder for treatment";
			space.spaceType = BoardConstants.sttreatment1;
			space.character = BoardConstants.tctreatment1;
			startx = TreatmentConstants.spTreatment1x;
			starty = TreatmentConstants.spTreatment1y;
			isEmpty = true;
			holdingCapacity = 1;

			// put the treatments that this treatmentholder can carry

			holds.Add(new TreatmentType(TreatmentConstants.ttTourniquet));
			holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
			holds.Add(new TreatmentType(TreatmentConstants.ttGauze));
			holds.Add(new TreatmentType(TreatmentConstants.ttAntiseptic));
			holds.Add(new TreatmentType(TreatmentConstants.ttAntibiotic));
			holds.Add(new TreatmentType(TreatmentConstants.ttDefib));



		} else if (treatmentHolderType == TreatmentHolderType.Treatment2){
			thType = TreatmentHolderType.Treatment2;
			title = "Treatment2";
			description = "Holder for treatment";
			space.spaceType = BoardConstants.sttreatment2;
			space.character = BoardConstants.tctreatment2;
			startx = TreatmentConstants.spTreatment2x;
			starty = TreatmentConstants.spTreatment2y;
			isEmpty = true;
			holdingCapacity = 1;

			// put the treatments that this treatmentholder can carry

			holds.Add(new TreatmentType(TreatmentConstants.ttTourniquet));
			holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
			holds.Add(new TreatmentType(TreatmentConstants.ttGauze));
			holds.Add(new TreatmentType(TreatmentConstants.ttAntiseptic));
			holds.Add(new TreatmentType(TreatmentConstants.ttAntibiotic));
			holds.Add(new TreatmentType(TreatmentConstants.ttDefib));

		} else if (treatmentHolderType == TreatmentHolderType.Treatment3){
			thType = TreatmentHolderType.Treatment3;
			title = "Treatment3";
			description = "Holder for treatment";
			space.spaceType = BoardConstants.sttreatment3;
			space.character = BoardConstants.tctreatment3;
			startx = TreatmentConstants.spTreatment3x;
			starty = TreatmentConstants.spTreatment3y;
			isEmpty = true;
			holdingCapacity = 1;


			// put the treatments that this treatmentholder can carry

			holds.Add(new TreatmentType(TreatmentConstants.ttTourniquet));
			holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
			holds.Add(new TreatmentType(TreatmentConstants.ttGauze));
			holds.Add(new TreatmentType(TreatmentConstants.ttAntiseptic));
			holds.Add(new TreatmentType(TreatmentConstants.ttAntibiotic));
			holds.Add(new TreatmentType(TreatmentConstants.ttDefib));


		} else if (treatmentHolderType == TreatmentHolderType.Treatment4){
			thType = TreatmentHolderType.Treatment4;
			title = "Treatment4";
			description = "Holder for treatment";
			space.spaceType = BoardConstants.sttreatment4;
			space.character = BoardConstants.tctreatment4;
			startx = TreatmentConstants.spTreatment4x;
			starty = TreatmentConstants.spTreatment4y;
			isEmpty = true;
			holdingCapacity = 1;

			// put the treatments that this treatmentholder can carry

			holds.Add(new TreatmentType(TreatmentConstants.ttTourniquet));
			holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
			holds.Add(new TreatmentType(TreatmentConstants.ttGauze));
			holds.Add(new TreatmentType(TreatmentConstants.ttAntiseptic));
			holds.Add(new TreatmentType(TreatmentConstants.ttAntibiotic));
			holds.Add(new TreatmentType(TreatmentConstants.ttDefib));

		}
	}

	internal string GetInformation(string spacer)
		{

			string information = title+" ("+space.character+
					") "+ description  + Environment.NewLine;
			return information;
		}





	/*
	type Microwave
		timeLeft as Integer
		usedBy as Integer [treatmentCount]
	endtype

	type Sink
		timeLeft as Integer
		useBy as Integer [treatmentCount]
	endtype

	type Bench
		holding as Treatment
	endtype

	type Chair
		full as Integer 
	endtype

	type TreatmentTable
		contains as Treatment
	endtype	
	*/


	// generate treatments 
	void GenerateTreatments(){
		// check if ready to generate
		// check if more treatments to give
		// check holder if empty
		// add new treatment
	}


	void Receive() {
		// bool received= false;
	}


	void Give() {
		// bool received= false;
	}


}
