// File: Treatment.agc
// Created: 24-10-25

#constant treatmentTypeCount 6

// Treatment Type - tt
#constant ttTourniquet   21
#constant ttBandage      22
#constant ttGauze        23
#constant ttAntiseptic   24
#constant ttAntibiotic   25
#constant ttCPR          26

type TreatmentType
	ttype as integer
	title as string
	description as string
endtype

type Treatment
	treatmentType as TreatmentType
	space as BoardSpace
	x as integer
	y as integer
endtype

global tourniquetType as TreatmentType
global bandageType as TreatmentType
global gauzeType as TreatmentType
global antisepticType as TreatmentType
global antibioticType as TreatmentType

function initTreatmentTypes()
	tourniquetType.ttype = ttTourniquet
	tourniquetType.title = "Tourniquet"
	tourniquetType.description = "Apply to limbs to staunch blood loss."
	
	bandageType.ttype = ttbandage
	bandageType.title = "bandage"
	bandageType.description = "Apply to limbs to staunch blood loss."

	gauzeType.ttype = ttgauze
	gauzeType.title = "gauze"
	gauzeType.description = "Apply to limbs to staunch blood loss."

	antisepticType.ttype = ttantiseptic
	antisepticType.title = "antiseptic"
	antisepticType.description = "Apply to limbs to staunch blood loss."

	antibioticType.ttype = ttantibiotic
	antibioticType.title = "antibiotic"
	antibioticType.description = "Apply to limbs to staunch blood loss."
endfunction


function initTreatments()
// initialise array of treatments for game
	treatments as Treatment[treatmentCount]
endfunction treatments


