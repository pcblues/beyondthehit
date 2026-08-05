// File: Patient.cs
// Author: 	Mark Osborne
namespace beyondthehit;

internal static class PatientConstants{
	internal const int bodyPartCount = 6;

	// body parts - bpt
	internal const int bptArmLeft     =1;
	internal const int bptArmRight    =2;
	internal const int bptLegLeft     =3;
	internal const int bptLegRight    =4;
	internal const int bptStomach     =5;
	internal const int bptHeart 		 =6;


	// start positions
	internal const int spHeadx        =6;
	internal const int spHeady        =3;
	internal const int spArmLeftx     =5;
	internal const int spArmLefty     =4;
	internal const int spLegLeftx     =5;
	internal const int spLegLefty     =6;
	internal const int spArmRightx    =7;
	internal const int spArmRighty    =4;
	internal const int spLegRightx    =7;
	internal const int spLegRighty    =6;
	internal const int spStomachx     =7;
	internal const int spStomachy     =5;
	internal const int spHeartx       =5;
	internal const int spHearty       =5;

}

class Patient
{
	// will allocation be kept while in game?

	int bodyTemperature;
	int bloodPressure;
	int brainFunction;
	int brainOxygen;
	int heartRate;
	bool hasAntibiotic;
	int antibioticTimer;
	bool hasCPR;
	int heartAttackProbability;
	internal BodyPart[] bodyParts;

	internal Patient(){
		bodyParts = new BodyPart [PatientConstants.bodyPartCount] ;
		

	}
}

internal class BodyPart
{
	internal BoardSpace space;
	
	int bodyParttype;
	internal int startx;
	internal int starty;
	int health;
	bool isAlive;
	bool isBleeding;
	bool isTourniqued;
	bool isInfected;
	int bleedRate;
	int infectionRate;
	int infectionBaseProbability;
	int bleedingBaseProbability;
	Treatment holding;

	// define the treatments that a body part accepts
	Treatment[] accepts;

	BodyPart(int bpType){

		if (bpType == PatientConstants.bptStomach) {
			bodyParttype = bpType;
			space.character = BoardConstants.tcstomach;
			space.description = "Stomach";
			space.spaceType = BoardConstants.ststomach;
			startx = PatientConstants.spStomachx;
			starty = PatientConstants.spStomachy;

			accepts = new Treatment[TreatmentConstants.treatmentTypeCount] ;
			// add treatments body part accepts

		} else 	if (bpType == PatientConstants.bptHeart) {
			bodyParttype = bpType;
			space.character = BoardConstants.tcheart;
			space.description = "Heart";
			space.spaceType = BoardConstants.stheart;
			startx = PatientConstants.spHeartx;
			starty = PatientConstants.spHearty;

			accepts = new Treatment[TreatmentConstants.treatmentTypeCount] ;
			// add treatments body part accepts

		} else 	if (bpType == PatientConstants.bptArmLeft) {
			bodyParttype = bpType;
			space.character = BoardConstants.tcarmleft;
			space.description = "ArmLeft";
			space.spaceType = BoardConstants.starmLeft;
			startx = PatientConstants.spArmLeftx;
			starty = PatientConstants.spArmLefty;

			accepts = new Treatment[TreatmentConstants.treatmentTypeCount] ;
			// add treatments body part accepts

		} else 	if (bpType == PatientConstants.bptArmRight) {
			bodyParttype = bpType;
			space.character = BoardConstants.tcarmright;
			space.description = "ArmRight";
			space.spaceType = BoardConstants.starmRight;

			startx = PatientConstants.spArmRightx;
			starty = PatientConstants.spArmRighty;

			accepts = new Treatment[TreatmentConstants.treatmentTypeCount] ;
			// add treatments body part accepts

		} else 	if (bpType == PatientConstants.bptLegLeft) {
			bodyParttype = bpType;
			space.character = BoardConstants.tclegleft;
			space.description = "LegLeft";
			space.spaceType = BoardConstants.stlegLeft;
			startx = PatientConstants.spLegLeftx;
			starty = PatientConstants.spLegLefty;

			accepts = new Treatment[TreatmentConstants.treatmentTypeCount] ;
			// add treatments body part accepts

		} else 	if (bpType == PatientConstants.bptLegRight) {
			bodyParttype = bpType;
			space.character = BoardConstants.tclegright;
			space.description = "StomLegRightach";
			space.spaceType = BoardConstants.stlegRight;
			startx = PatientConstants.spLegRightx;
			starty = PatientConstants.spLegRighty;

			accepts = new Treatment[TreatmentConstants.treatmentTypeCount] ;
			// add treatments body part accepts
		}
		
	}
}


