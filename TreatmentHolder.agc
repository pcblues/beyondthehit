// File: TreatmentHolder.agc
// Created: 24-10-27


/* Treatment Holders 
	- receive/provide treatments
	- don't move
	- includes body parts and sink,etc.
*/

#constant treatmentCount = 50
#constant treatmentHolderCount = 50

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
#constant thHeart       10
#constant thArmLeft     11
#constant thArmRight    12
#constant thLegLeft     13
#constant thLegRight    14
#constant thStomach     15

#constant thBench       21
#constant thMicrowave   23
#constant thSink        24

#constant thTourniquet  35
#constant thBandage     36
#constant thGauze       37
#constant thAntiseptic  38
#constant thAntibiotics 39


type TreatmentHolder
	space as BoardSpace
	thType as integer 
	startx as integer
	starty as integer
	title as string
	description as string
	holding as Treatment
	timeLeft as integer
	replaceTime as integer
	accepts as TreatmentType[treatmentTypeCount]
	canGive as integer
	canReceive as integer
endtype

/*
Heart as TreatmentHolder
	thType = thHeart
	startx = 1
endtype
*/

function initTreatmentHolders()
	treatmentHolders as TreatmentHolder [treatmentHolderCount]
	
	th as TreatmentHolder
	
	th.thType = thHeart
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

function processTime()
	

endfunction

function receive()
	received as integer = false
	
endfunction received

function give()
	received as integer = false
	
endfunction received


function generateTreatment()

endfunction

