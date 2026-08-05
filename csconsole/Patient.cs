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
	BodyPart[] bodyParts;

	Patient(){
		bodyParts = new BodyPart [PatientConstants.bodyPartCount] ;
		

	}
}

class BodyPart
{
	BoardSpace space;
	int startx;
	int starty;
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

	BodyPart(){
		accepts = new Treatment[TreatmentConstants.treatmentTypeCount] ;
	}
}


void initBodyParts()
{
	BodyPart[bodyPartCount] bodyParts= new BodyPart();
	int idx =1;
	
	BodyPart bpStomach = new BodyPart();
	bpStomach.space.character = tcStomach;
	bpStomach.space.description = "Stomach";
	bpStomach.space.spaceType = stStomach;
	bpStomach.startx = spStomachx;
	bpStomach.starty = spStomachy;
	bodyParts[idx]=bpStomach;
	idx = idx+1;


	BodyPart bpHeart= new BodyPart();
	bpHeart.space.character = tcheart;
	bpHeart.space.description = "Heart";
	bpHeart.space.spaceType = stheart;
	bpHeart.startx = spHeartx;
	bpHeart.starty = spHearty;
	bodyParts[idx]=bpHeart;
	idx = idx+1;

	BodyPart bpArmLeft= new BodyPart();
	bpArmLeft.space.character = tcArmLeft;
	bpArmLeft.space.description = "ArmLeft";
	bpArmLeft.space.spaceType = stArmLeft;
	bpArmLeft.startx = spArmLeftx;
	bpArmLeft.starty = spArmLefty;
	bodyParts[idx]=bpArmLeft;
	idx = idx+1;

	BodyPart bpArmRight= new BodyPart();
	bpArmRight.space.character = tcArmRight;
	bpArmRight.space.description = "ArmRight"
	bpArmRight.space.spaceType = stArmRight;
	bpArmRight.startx = spArmRightx;
	bpArmRight.starty = spArmRighty;
	bodyParts[idx]=bpArmRight;
	idx = idx+1;

	BodyPart bpLegLeft= new BodyPart();
	bpLegLeft.space.character = tcLegLeft;
	bpLegLeft.space.description = "LegLeft";
	bpLegLeft.space.spaceType = stLegLeft;
	bpLegLeft.startx = spLegLeftx;
	bpLegLeft.starty = spLegLefty;
	bodyParts[idx]=bpLegLeft;
	idx = idx+1;

	BodyPart bpLegRight= new BodyPart();
	bpLegRight.space.character = tcLegRight;
	bpLegRight.space.description = "LegRight";
	bpLegRight.space.spaceType = stLegRight;
	bpLegRight.startx = spLegRightx;
	bpLegRight.starty = spLegRighty;
	bodyParts[idx]=bpLegRight;
	idx = idx+1;


}
