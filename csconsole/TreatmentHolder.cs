// File: 	TreatmentHolder.cs
// Author: 	Mark Osborne
namespace beyondthehit;

class TreatmentHolder()
{
/* Treatment Holders 
	- receive/provide treatments
	- don't move
	- includes body parts and sink,etc.
*/

#constant treatmentCount = 50
#constant treatmentHolderCount = 50

// thc - TreatmentHolder character

#constant thcBench      "="
#constant thcMicrowave  "m"
#constant thcSink       "s"
#constant thcTreatment1 "1"
#constant thcTreatment2 "2"
#constant thcTreatment3 "3"
#constant thcTreatment4 "4"


// TreatmentHolder positions
#constant spSinkx = 2
#constant spSinky = 4
#constant spBenchx = 2
#constant spBenchy = 5
#constant spMicrowavex = 2
#constant spMicrowavey = 6
#constant spTreatment1x = 10
#constant spTreatment1y = 4
#constant spTreatment2x = 10
#constant spTreatment2y = 5
#constant spTreatment3x = 10
#constant spTreatment3y = 6
#constant spTreatment4x = 10
#constant spTreatment4y = 7


// TreatmentHolderType - th
#constant thtBench       21
#constant thtMicrowave   23
#constant thtSink        24
#constant thtTourniquet  35
#constant thtBandage     36
#constant thtGauze       37
#constant thtAntiseptic  38
#constant thtAntibiotics 39


type TreatmentHolder
	space as BoardSpace
	thType as integer 
	startx as integer
	starty as integer
	title as string
	description as string
	isEmpty as integer
	holding as Treatment
	timeLeft as integer
	replaceTime as integer
	holds as TreatmentType[treatmentTypeCount]
	// do as functions, isholding, right type, etc.
	// canGive as integer
	// canReceive as integer
	
	// assume only one of this type?
	totalTreatments as integer
endtype


function initTreatmentHolders()
	treatmentHolders as TreatmentHolder [treatmentHolderCount]

				
	idx as integer = 1
	
	thBench as TreatmentHolder
	
	thBench.title = "Bench"
	thBench.description = "Store treatments here"
	thBench.space.spaceType = stBench
	thBench.space.character = thcBench
	thBench.startx = spBenchx
	thBench.starty = spBenchy
	thBench.isEmpty = true
	
	treatmentHolders[idx]=thBench
	idx = idx+1
	

	thMicrowave as TreatmentHolder
	
	thMicrowave.title = "Microwave"
	thMicrowave.description = "Disinfect gauze and bandages"
	thMicrowave.space.spaceType = stMicrowave
	thMicrowave.space.character = thcMicrowave
	thMicrowave.startx = spMicrowavex
	thMicrowave.starty = spMicrowavey
	thMicrowave.isEmpty = true
	
	treatmentHolders[idx]=thMicrowave
	idx = idx+1

	
	
	thSink as TreatmentHolder
	
	thSink.title = "Sink"
	thSink.description = "Clean Gauze and Bandages here"
	thSink.space.spaceType = stSink
	thSink.space.character = thcSink
	thSink.startx = spSinkx
	thSink.starty = spSinky
	thSink.isEmpty = true
	
	treatmentHolders[idx]=thSink
	idx = idx+1
	
	

	
	thTreatment1 as TreatmentHolder
	
	thTreatment1.title = "Treatment1"
	thTreatment1.description = "Holder for treatment"
	thTreatment1.space.spaceType = stTreatment1
	thTreatment1.space.character = thcTreatment1
	thTreatment1.startx = spTreatment1x
	thTreatment1.starty = spTreatment1y
	thTreatment1.isEmpty = true
	
	treatmentHolders[idx]=thTreatment1
	idx = idx+1
	
	
	
	thTreatment2 as TreatmentHolder
	
	thTreatment2.title = "Treatment2"
	thTreatment2.description = "Holder for treatment"
	thTreatment2.space.spaceType = stTreatment2
	thTreatment2.space.character = thcTreatment2
	thTreatment2.startx = spTreatment2x
	thTreatment2.starty = spTreatment2y
	thTreatment2.isEmpty = true
	
	treatmentHolders[idx]=thTreatment2
	idx = idx+1
	
	
	
	thTreatment3 as TreatmentHolder
	
	thTreatment3.title = "Treatment3"
	thTreatment3.description = "Holder for treatment"
	thTreatment3.space.spaceType = stTreatment3
	thTreatment3.space.character = thcTreatment3
	thTreatment3.startx = spTreatment3x
	thTreatment3.starty = spTreatment3y
	thTreatment3.isEmpty = true
	
	treatmentHolders[idx]=thTreatment3
	idx = idx+1
	
	
	
	thTreatment4 as TreatmentHolder
	
	thTreatment4.title = "Treatment4"
	thTreatment4.description = "Holder for treatment"
	thTreatment4.space.spaceType = stTreatment4
	thTreatment4.space.character = thcTreatment4
	thTreatment4.startx = spTreatment4x
	thTreatment4.starty = spTreatment4y
	thTreatment4.isEmpty = true
	
	treatmentHolders[idx]=thTreatment4
	idx = idx+1
	
	


/*
global bpChair as BoardSpace
bpChair.spacetype = stchair
bpChair.character = tcchair
bpChair.description = "Chair"

global bpBench as BoardSpace
bpBench.spacetype = stbench
bpBench.character = tcbench
bpBench.description = "Bench"

global bpMicrowave as BoardSpace
bpMicrowave.spacetype = stmicrowave
bpMicrowave.character = tcmicrowave
bpMicrowave.description = "Microwave"

global bpSink as BoardSpace
bpSink.spaceType = stsink
bpSink.character = tcsink
bpSink.description = "Sink"

global bpTreatment1 as BoardSpace
bpTreatment1.spacetype = sttreatment1
bpTreatment1.character = tctreatment1
bpTreatment1.description = "Treatment 1"

global bpTreatment2 as BoardSpace
bpTreatment2.spacetype = sttreatment2
bpTreatment2.character = tctreatment2
bpTreatment2.description = "Treatment 2"

global bpTreatment3 as BoardSpace
bpTreatment3.spacetype = sttreatment3
bpTreatment3.character = tctreatment3
bpTreatment3.description = "Treatment 3"

global bpTreatment4 as BoardSpace
bpTreatment4.spacetype = sttreatment4
bpTreatment4.character = tctreatment4
bpTreatment4.description = "Treatment 4"
*/

/*
type Microwave
	timeLeft as Integer
	usedBy as Integer [treatmentCount]
endtype

type Sink
	timeLeft as Integer
	useBy as Integer [treatmentCount]
endtype

type Bench
	holding as Treatment
endtype

type Chair
	full as Integer 
endtype

type TreatmentTable
	contains as Treatment
endtype	
*/
	
endfunction treatmentHolders

// generate treatments 
function generateTreatments()
	// check if ready to generate
	// check if more treatments to give
	// check holder if empty
	// add new treatment
	
	

endfunction

function receive()
	received as integer = false
	
endfunction received

function give()
	received as integer = false
	
endfunction received

	
}
