// File: Patient.agc
// Created: 24-10-21
#constant armLeft 1
#constant armRight 2
#constant legLeft 3
#constant legRight 4
#constant stomach 5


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


function initBodyParts()
endfunction