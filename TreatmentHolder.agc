// File: TreatmentHolder.agc
// Created: 24-10-27


/* Treatment Holders 
	- receive/provide treatments
	- don't move
	- includes body parts and sink,etc.
*/

#constant treatmentCount = 50
#constant treatmentHolderCount = 50

// thc - TreatmentHolder character

#constant thcBench = "="

// TreatmentHolder positions
#constant spSinkx = 2
#constant spSinky = 4
#constant spBenchx = 2
#constant spBenchy = 5
#constant spMicrowavex = 2
#constant spMicrowavey = 6
#constant spChairx = 2
#constant spChairy =7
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

/*
Heart as TreatmentHolder
	thType = thHeart
	startx = 1
endtype
*/

function initTreatmentHolders()
	treatmentHolders as TreatmentHolder [treatmentHolderCount]

				
	idx as integer = 1
	
	thBench as TreatmentHolder
	
	thBench.space.description = "Bench"
	thBench.space.spaceType = stBench
	thBench.space.character = thcBench
	thBench.startx = spBenchx
	thBench.starty = spBenchy
	thBench.isEmpty = true
	
	treatmentHolders[idx]=thBench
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

