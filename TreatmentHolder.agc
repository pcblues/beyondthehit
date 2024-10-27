// File: TreatmentHolder.agc
// Created: 24-10-27


/* Treatment Holders 
	- receive/provide treatments
	- don't move
	- includes body parts and sink,etc.
*/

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


Heart as TreatmentHolder
	thType = thHeart
endtype

function initTreatmentHolders(level as integer)
	treatmentHolders as Treatment [treatmentHolderCount]
	
	th as TreatmentHolder
	
	th.thType = thHeart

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


function generate()

endfunction