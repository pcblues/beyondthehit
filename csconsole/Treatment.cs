// File: 	Treatment.cs
// Author: 	Mark Osborne
namespace beyondthehit;

static class TreatmentConstants {
	internal const int treatmentCount = 50;
	internal const int treatmentHolderCount = 50;

	// thc - TreatmentHolder character

	internal const string thcBench      ="=";
	internal const string thcMicrowave  ="m";
	internal const string thcSink       ="s";
	internal const string thcTreatment1 ="1";
	internal const string thcTreatment2 ="2";
	internal const string thcTreatment3 ="3";
	internal const string thcTreatment4 ="4";


	// TreatmentHolder positions
	internal const int spSinkx = 2;
	internal const int spSinky = 4;
	internal const int spBenchx = 2;
	internal const int spBenchy = 5;
	internal const int spMicrowavex = 2;
	internal const int spMicrowavey = 6;
	internal const int spTreatment1x = 10;
	internal const int spTreatment1y = 4;
	internal const int spTreatment2x = 10;
	internal const int spTreatment2y = 5;
	internal const int spTreatment3x = 10;
	internal const int spTreatment3y = 6;
	internal const int spTreatment4x = 10;
	internal const int spTreatment4y = 7;


	// TreatmentHolderType - th
	internal const int thtBench       =21;
	internal const int thtMicrowave   =23;
	internal const int thtSink        =24;
	internal const int thtTourniquet  =35;
	internal const int thtBandage     =36;
	internal const int thtGauze       =37;
	internal const int thtAntiseptic  =38;
	internal const int thtAntibiotics =39;

	internal const int thtTreatment1     =40;
	internal const int thtTreatment2     =41;
	internal const int thtTreatment3     =42;
	internal const int thtTreatment4     =43;

	// Treatment Type - tt
	internal const int ttTourniquet   =21;
	internal const int ttBandage      =22;
	internal const int ttGauze        =23;
	internal const int ttAntiseptic   =24;
	internal const int ttAntibiotic   =25;
	internal const int ttDefib        =26;

	internal const int treatmentTypeCount =6;


}


internal class  TreatmentType{
	internal int ttype;
	internal string title;
	internal string description;

	internal TreatmentType(){
		ttype = 0;
		title = "Unknown";
		description = "Unknown";
	}
	internal TreatmentType(int treatmentType)
	{
		ttype = 0;
		title = "Unknown";
		description = "Unknown";

		if (treatmentType == TreatmentConstants.ttTourniquet) {
			ttype = TreatmentConstants.ttTourniquet;
			title = "Tourniquet";
			description = "Apply to limbs to cut blood supply.";
		} else if (treatmentType == TreatmentConstants.ttBandage) {
			ttype = TreatmentConstants.ttBandage;
			title = "Bandage";
			description = "Apply to limbs (not compound fractures) to prevent blood loss.";
		} else if (treatmentType == TreatmentConstants.ttGauze) {
			ttype = TreatmentConstants.ttGauze;
			title = "Gauze and Bandage";
			description = "Apply to stomach and compound fractures to prevent blood loss.";
		} else if (treatmentType == TreatmentConstants.ttAntiseptic) {
			ttype = TreatmentConstants.ttAntiseptic;
			title = "Antiseptic";
			description = "Apply to limbs to staunch infection.";
		} else if (treatmentType == TreatmentConstants.ttAntibiotic) {
			ttype = TreatmentConstants.ttAntibiotic;
			title = "Antibiotic";
			description = "Apply to stomach to stop infection of whole body.";
		} else if (treatmentType == TreatmentConstants.ttDefib) {
			ttype = TreatmentConstants.ttDefib;
			title = "Defibrillator";
			description = "Apply to heart to restart it.";
		}
	}
}


internal class Treatment{
	internal TreatmentType treatmentType= new();
	internal BoardSpace space = new();
	internal int x = -1;
	internal int y = -1;

}



