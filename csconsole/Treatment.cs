// File: 	Treatment.cs
// Author: 	Mark Osborne
namespace beyondthehit;

internal enum TreatmentTypeType
{
	None,
 	Tourniquet,
	Bandage,
	Gauze,
	Antiseptic,
	Antibiotic,
	Defib

}

static class TreatmentConstants {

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


	// Treatment Type - tt

	//internal const int ttNone 		  =20;
/* 	internal const int ttTourniquet   =21;
	internal const int ttBandage      =22;
	internal const int ttGauze        =23;
	internal const int ttAntiseptic   =24;
	internal const int ttAntibiotic   =25;
	internal const int ttDefib        =26; // only one
 */




}


internal class  TreatmentType{
	internal TreatmentTypeType ttype;
	internal string title;
	internal string description;
	internal string character;
	// does it stop injury getting worse?
	internal int treatmentStem;


	internal TreatmentType(){
		ttype = TreatmentTypeType.None;
		title = "Unknown";
		description = "Unknown";
		character = "?";
	}
	internal TreatmentType(TreatmentTypeType treatmentType)
	{
		ttype = TreatmentTypeType.None;
		title = "Unknown";
		description = "Unknown";
		character = "?";

		if (treatmentType == TreatmentTypeType.Tourniquet) {
			ttype = TreatmentTypeType.Tourniquet;
			title = "Tourniquet";
			description = "Apply to limbs to cut blood supply.";
			character = BoardConstants.tctorniquet;
			treatmentStem = 0;
		} else if (treatmentType == TreatmentTypeType.Bandage) {
			ttype = TreatmentTypeType.Bandage;
			title = "Bandage";
			description = "Apply to limbs (not compound fractures) to prevent blood loss.";
			character = BoardConstants.tcbandage;
			treatmentStem = 0;
		} else if (treatmentType == TreatmentTypeType.Gauze) {
			ttype = TreatmentTypeType.Gauze;
			title = "Gauze and Bandage";
			description = "Apply to stomach and compound fractures to prevent blood loss.";
			character = BoardConstants.tcgauze;
			treatmentStem = 1;
		} else if (treatmentType == TreatmentTypeType.Antiseptic) {
			ttype = TreatmentTypeType.Antiseptic;
			title = "Antiseptic";
			description = "Apply to limbs to staunch infection.";
			character = BoardConstants.tcantiseptic;
			treatmentStem = 0;
		} else if (treatmentType == TreatmentTypeType.Antibiotic) {
			ttype = TreatmentTypeType.Antibiotic;
			title = "Antibiotic";
			description = "Apply to stomach to stop infection of whole body.";
			character = BoardConstants.tcantibiotics;
			treatmentStem = 0;
		} else if (treatmentType == TreatmentTypeType.Defib) {
			ttype = TreatmentTypeType.Defib;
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

	internal Treatment (TreatmentTypeType treatmentTypeType)
	{
		// Set defaults
		// TODO: how to not check for invalid characteristics? Zero them?
		treatmentType = new TreatmentType(treatmentTypeType);
		if (treatmentTypeType == TreatmentTypeType.Bandage)
		{
			rechargeAction = "Wash";
			rechargeTime = 5;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = 5;
			maxDoctorExhaustion = 10;
		}
		else if (treatmentTypeType == TreatmentTypeType.Gauze)
		{
			rechargeAction = "Disinfect";
			rechargeTime = 3;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = 5;
			maxDoctorExhaustion = 10;
		}
		else if (treatmentTypeType == TreatmentTypeType.Tourniquet)
		{
			rechargeTime = 0;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = -1;
			maxDoctorExhaustion = 7;
		}
		else if (treatmentTypeType == TreatmentTypeType.Antibiotic)
		{
			rechargeTime = 0;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = 5;
			maxDoctorExhaustion = 0;
		}
		else if (treatmentTypeType == TreatmentTypeType.Antiseptic)
		{
			rechargeTime = 0;
 			rechargeTimeLeft = 0;
	 		effectiveTimeLeft = 0;
			effectiveTime = 5;
			maxDoctorExhaustion = 0;
		}
		else if (treatmentTypeType == TreatmentTypeType.Defib)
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




