// File: 	Treatment.cs
// Author: 	Mark Osborne
namespace beyondthehit;

class Treatment()
{
#constant treatmentTypeCount 6

// Treatment Type - tt
#constant ttTourniquet   21
#constant ttBandage      22
#constant ttGauze        23
#constant ttAntiseptic   24
#constant ttAntibiotic   25
#constant ttDefib        26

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
global defibType as TreatmentType

function initTreatmentTypes()
	tourniquetType.ttype = ttTourniquet
	tourniquetType.title = "Tourniquet"
	tourniquetType.description = "Apply to limbs to cut blood supply."
	
	bandageType.ttype = ttbandage
	bandageType.title = "Bandage"
	bandageType.description = "Apply to limbs (not compound fractures) to prevent blood loss."

	gauzeType.ttype = ttgauze
	gauzeType.title = "Gauze and Bandage"
	gauzeType.description = "Apply to stomach and compound fractures to prevent blood loss."

	antisepticType.ttype = ttantiseptic
	antisepticType.title = "Antiseptic"
	antisepticType.description = "Apply to limbs to staunch infection."

	antibioticType.ttype = ttantibiotic
	antibioticType.title = "Antibiotic"
	antibioticType.description = "Apply to stomach to stop infection of whole body."

	defibType.ttype = ttantibiotic
	defibType.title = "Defibrillator"
	defibType.description = "Apply to heart to restart it."
endfunction


function initTreatments()
// initialise array of treatments for game
	treatments as Treatment[treatmentCount]
endfunction treatments

	
}

