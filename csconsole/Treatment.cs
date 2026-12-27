// File: 	Treatment.cs
// Author: 	Mark Osborne
namespace beyondthehit;

static class TreatmentConstants {
	// thc - TreatmentHolder character

	//internal const string thcBench      ="=";
	//internal const string thcMicrowave  ="m";
	//internal const string thcSink       ="s";
	//internal const string thcTreatment1 ="1";
	//internal const string thcTreatment2 ="2";
	//internal const string thcTreatment3 ="3";
	//internal const string thcTreatment4 ="4";


	// TreatmentHolder positions
	internal const int spSinkx = 1;
	internal const int spSinky = 3;
	internal const int spBenchx = 1;
	internal const int spBenchy = 4;
	internal const int spMicrowavex = 1;
	internal const int spMicrowavey = 5;
	internal const int spTreatment1x = 9;
	internal const int spTreatment1y = 3;
	internal const int spTreatment2x = 9;
	internal const int spTreatment2y = 4;
	internal const int spTreatment3x = 9;
	internal const int spTreatment3y = 5;
	internal const int spTreatment4x = 9;
	internal const int spTreatment4y = 6;


	// TreatmentHolderType - th
	internal const int thtNone        =20;
	internal const int thtBench       =21;
	internal const int thtMicrowave   =23;
	internal const int thtSink        =24;
	internal const int thtTreatment1     =40;
	internal const int thtTreatment2     =41;
	internal const int thtTreatment3     =42;
	internal const int thtTreatment4     =43;

	// Treatment Type - tt

	//internal const int ttNone 		  =20;
	internal const int ttTourniquet   =21;
	internal const int ttBandage      =22;
	internal const int ttGauze        =23;
	internal const int ttAntiseptic   =24;
	internal const int ttAntibiotic   =25;
	internal const int ttDefib        =26; // only one





}


internal class  TreatmentType{
	internal int ttype;
	internal string title;
	internal string description;
	internal string character;
	// does it stop injury getting worse?
	internal int treatmentStem;


	internal TreatmentType(){
		ttype = 0;
		title = "Unknown";
		description = "Unknown";
		character = "?";
	}
	internal TreatmentType(int treatmentType)
	{
		ttype = 0;
		title = "Unknown";
		description = "Unknown";
		character = "?";

		if (treatmentType == TreatmentConstants.ttTourniquet) {
			ttype = TreatmentConstants.ttTourniquet;
			title = "Tourniquet";
			description = "Apply to limbs to cut blood supply.";
			character = BoardConstants.tctorniquet;
			treatmentStem = 0;
		} else if (treatmentType == TreatmentConstants.ttBandage) {
			ttype = TreatmentConstants.ttBandage;
			title = "Bandage";
			description = "Apply to limbs (not compound fractures) to prevent blood loss.";
			character = BoardConstants.tcbandage;
			treatmentStem = 0;
		} else if (treatmentType == TreatmentConstants.ttGauze) {
			ttype = TreatmentConstants.ttGauze;
			title = "Gauze and Bandage";
			description = "Apply to stomach and compound fractures to prevent blood loss.";
			character = BoardConstants.tcgauze;
			treatmentStem = 1;
		} else if (treatmentType == TreatmentConstants.ttAntiseptic) {
			ttype = TreatmentConstants.ttAntiseptic;
			title = "Antiseptic";
			description = "Apply to limbs to staunch infection.";
			character = BoardConstants.tcantiseptic;
			treatmentStem = 0;
		} else if (treatmentType == TreatmentConstants.ttAntibiotic) {
			ttype = TreatmentConstants.ttAntibiotic;
			title = "Antibiotic";
			description = "Apply to stomach to stop infection of whole body.";
			character = BoardConstants.tcantibiotics;
			treatmentStem = 0;
		} else if (treatmentType == TreatmentConstants.ttDefib) {
			ttype = TreatmentConstants.ttDefib;
			title = "Defibrillator";
			description = "Apply to heart to restart it.";
			character = BoardConstants.tcdefib;
			treatmentStem = 0;
		}
	}
}


internal class Treatment{

	// put these three under one class? 
	// just factor the types of values
	// rechargeTime, rechargeTimeLeft,effectiveTimeLeft, effectiveTime, maxDoctorExhaustion

/* 	double chargeTime = 0;
	double disinfectTime = 0;
	double washTime = 0;
	double effectivenessTime = 0;
	double disinfectTimeLeft = 0;
	double washTimeLeft = 0;
	double effectivenessTimeLeft = 0;
 */

 	internal double rechargeTime = 0;
 	internal double rechargeTimeLeft = 0;
	internal double effectiveTimeLeft = 0;
	internal double effectiveTime = 0;
	internal double maxDoctorExhaustion = 10000;
	internal string rechargeAction = "";


	internal TreatmentType treatmentType;

	internal Treatment (int treatmentTypeID)
	{
		// Set defaults
		// TODO: how to not check for invalid characteristics? Zero them?
		treatmentType = new TreatmentType(treatmentTypeID);
		if (treatmentTypeID == TreatmentConstants.ttBandage)
		{
			rechargeAction = "Wash";
			rechargeTime = 5;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = 5;
			maxDoctorExhaustion = 10;
		}
		else if (treatmentTypeID == TreatmentConstants.ttGauze)
		{
			rechargeAction = "Disinfect";
			rechargeTime = 3;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = 5;
			maxDoctorExhaustion = 10;
		}
		else if (treatmentTypeID == TreatmentConstants.ttTourniquet)
		{
			rechargeTime = 0;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = -1;
			maxDoctorExhaustion = 7;
		}
		else if (treatmentTypeID == TreatmentConstants.ttAntibiotic)
		{
			rechargeTime = 0;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = 5;
			maxDoctorExhaustion = 0;
		}
		else if (treatmentTypeID == TreatmentConstants.ttAntiseptic)
		{
			rechargeTime = 0;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = 5;
			maxDoctorExhaustion = 0;
		}
		else if (treatmentTypeID == TreatmentConstants.ttDefib)
		{
			rechargeAction = "Recharge";
			rechargeTime = 0;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = 0;
			maxDoctorExhaustion = 15;
		}
	}

	// do we need these if they are carried by player, bodypart, treatmentholder?
	//internal BoardSpace space = new();
	//internal int x = -1;
	//internal int y = -1;


	internal string GetInformationShort(string spacer)
	{
		string information = spacer +treatmentType.title +
			" ("+treatmentType.character+") " +
			treatmentType.description;
		return information;
	}

	internal string GetInformation(string spacer)
	{
		string information = spacer +treatmentType.title +
			" ("+treatmentType.character+") " +
			treatmentType.description + Environment.NewLine;

		information += spacer+spacer+$"{rechargeAction} Time: {rechargeTimeLeft}/{rechargeTime}" + Environment.NewLine;
		information += spacer+spacer+$"Effectiveness Time: {effectiveTimeLeft}/{effectiveTime}" + Environment.NewLine;
		information += spacer+spacer+$"Max Doctor Exhaustion: {maxDoctorExhaustion}" + Environment.NewLine+ Environment.NewLine;
		return information;
	}
}




