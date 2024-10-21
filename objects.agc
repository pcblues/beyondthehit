// File: objects.agc
// Created: 24-10-21

#constant true  1
#constant false 0



type Game
	showHints as Integer
	board as Board
	
endtype

type Board
	spaces as BoardSpace [9,7] // x,y 1-based arrays
endtype

type BoardSpace
	content
	isPlayerTarget as Integer
endtype

type Level
	title as String
	timeSpeed as Integer // set clock speed at start of level
endtype

type Player
	space as BoardSpace 
	exhaustion as Integer // can define constants
endtype

type BodyPart
	space as BoardSpace
	name as String
	
endtype

type Patient
	bloodPressure as Integer
	brainFunction as Integer

endtype

type Treatment
	treatmentType as Integer 
	
endtype

type Microwave
	timeLeft as Integer
endtype

type Sink
	timeLeft as Integer
endtype

type Bench
	contains
endtype

type Chair
	full as Integer 
endtype

type TreatmentTable
	contains as Treatment
endtype

type Clock
	hour as Integer
	minute as Integer
	speedMultiplier as Integer
endtype

type PingMachine
	value1 as Integer // heartrate
	value2 as Integer // blood pressure or body temperature
endtype

type UIPingMachine
	pingMachine as PingMachine
endtype

type UIPlayerStatus
	player as Player
endtype

type UIPlayer
	player as Player
endtype

type UIPatientStatus
	patient as Patient
endtype

type UIPatient
	patient as Patient
endtype

type UITreatmentTable
	position1 as Treatment
	position2 as Treatment 
	position3 as Treatment
endtype

type UITreatmentTablePosition
	treatment as Treatment
endtype

type UIChair
	chair as Chair
endtype

type UIClock
	clock as Clock
endtype

type UIScreen
	board as Board
endtype

type UIShowHints
	showHints as Integer
endtype