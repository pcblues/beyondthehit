// File: Patient.agc
// Created: 24-10-21

type BodyPart
	space as BoardSpace
	name as String
	
endtype

type Patient
	bloodPressure as Integer
	brainFunction as Integer
	armLeft as BodyPart
	armRight as BodyPart
	legLeft as BodyPart
	legRight as BodyPart
	stomach as BodyPart
	
endtype


