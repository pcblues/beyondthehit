// File: Patient.agc
// Created: 24-10-21

#constant bodyPartCount 7

// body parts - bp
#constant bpArmLeft 1
#constant bpArmRight 2
#constant bpLegLeft 3
#constant bpLegRight 4
#constant bpStomach 5
#constant bpHeart 6
#constant bpHead 7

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
/*
global bpArmLeft as BoardSpace
bpArmLeft.spacetype = starmLeft
bpArmLeft.character = tcarmleft
bpArmLeft.description = "Left Arm"

global bpArmRight as BoardSpace
bpArmRight.spacetype = starmRight
bpArmRight.character = tcarmRight
bpArmRight.description = "Right Arm"

global bpLegLeft as BoardSpace
bpLegLeft.spacetype = stlegleft
bpLegLeft.character = tclegleft
bpLegLeft.description = "Left Leg"

global bpLegRight as BoardSpace
bpLegRight.spacetype = stlegRight
bpLegRight.character = tclegRight
bpLegRight.description = "Right Leg"

global bpStomach as BoardSpace
bpStomach.spacetype = ststomach
bpStomach.character = tcstomach
bpStomach.description = "Stomach"


global bpHead as Boardspace
bpHead.spaceType = sthead
bpHead.character = tchead
bpHead.description = "Head"


global bpHead as Boardspace
bpHead.spaceType = stheart
bpHead.character = tcheart
bpHead.description = "Heart"
*/

type BodyPart
	space as BoardSpace
	title as string
	health as integer
	isAlive as integer
	isBleeding as integer
	isTourniqued as integer
	isInfected as integer
	bleedRate as integer
	infectionRate as integer
	infectionBaseProbability as integer
	bleedingBaseProbability as integer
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
	bodyParts as integer [bodyPartCount]
	
endtype

function initPatient()
	patient as Patient
endfunction patient

function initBodyParts()
	bodyParts as BodyPart [bodyPartCount]
endfunction bodyParts