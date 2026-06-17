// File: Patient.cs
// Author: 	Mark Osborne
namespace BTH;

class Patient()
{
#constant bodyPartCount 6

// body parts - bpt
#constant bptArmLeft 1
#constant bptArmRight 2
#constant bptLegLeft 3
#constant bptLegRight 4
#constant bptStomach 5
#constant bptHeart 6


// start positions
#constant spHeadx        6
#constant spHeady        3
#constant spArmLeftx     5
#constant spArmLefty     4
#constant spLegLeftx     5
#constant spLegLefty     6
#constant spArmRightx    7
#constant spArmRighty    4
#constant spLegRightx    7
#constant spLegRighty    6
#constant spStomachx     7
#constant spStomachy     5
#constant spHeartx       5
#constant spHearty       5

// will allocation be kept while in game?

type BodyPart
	space as BoardSpace
	startx as integer
	starty as integer
	health as integer
	isAlive as integer
	isBleeding as integer
	isTourniqued as integer
	isInfected as integer
	bleedRate as integer
	infectionRate as integer
	infectionBaseProbability as integer
	bleedingBaseProbability as integer
	holding as Treatment
	accepts as Treatment[treatmentTypeCount]
endtype


type Patient
	bodyTemperature as integer
	bloodPressure as Integer
	brainFunction as Integer
	brainOxygen as integer
	heartRate as integer
	hasAntibiotic as integer
	antibioticTimer as integer
	hasCPR as integer
	heartAttackProbability as integer
	bodyParts as BodyPart [bodyPartCount]
endtype





function initPatient()
	patient as Patient
	patient.bodyParts = initBodyParts()


endfunction patient

function initBodyParts()
	bodyParts as BodyPart[bodyPartCount]
	idx as integer = 1
	bpStomach as BodyPart
	bpStomach.space.character = tcStomach
	bpStomach.space.description = "Stomach"
	bpStomach.space.spaceType = stStomach
	bpStomach.startx = spStomachx
	bpStomach.starty = spStomachy
	bodyParts[idx]=bpStomach
	idx = idx+1


	bpHeart as BodyPart
	bpHeart.space.character = tcheart
	bpHeart.space.description = "Heart"
	bpHeart.space.spaceType = stheart
	bpHeart.startx = spHeartx
	bpHeart.starty = spHearty
	bodyParts[idx]=bpHeart
	idx = idx+1

	bpArmLeft as BodyPart
	bpArmLeft.space.character = tcArmLeft
	bpArmLeft.space.description = "ArmLeft"
	bpArmLeft.space.spaceType = stArmLeft
	bpArmLeft.startx = spArmLeftx
	bpArmLeft.starty = spArmLefty
	bodyParts[idx]=bpArmLeft
	idx = idx+1

	bpArmRight as BodyPart
	bpArmRight.space.character = tcArmRight
	bpArmRight.space.description = "ArmRight"
	bpArmRight.space.spaceType = stArmRight
	bpArmRight.startx = spArmRightx
	bpArmRight.starty = spArmRighty
	bodyParts[idx]=bpArmRight
	idx = idx+1

	bpLegLeft as BodyPart
	bpLegLeft.space.character = tcLegLeft
	bpLegLeft.space.description = "LegLeft"
	bpLegLeft.space.spaceType = stLegLeft
	bpLegLeft.startx = spLegLeftx
	bpLegLeft.starty = spLegLefty
	bodyParts[idx]=bpLegLeft
	idx = idx+1

	bpLegRight as BodyPart
	bpLegRight.space.character = tcLegRight
	bpLegRight.space.description = "LegRight"
	bpLegRight.space.spaceType = stLegRight
	bpLegRight.startx = spLegRightx
	bpLegRight.starty = spLegRighty
	bodyParts[idx]=bpLegRight
	idx = idx+1


endfunction bodyParts
}
