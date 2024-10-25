// File: objects.agc
// Created: 24-10-21

#constant true  1
#constant false 0

// level constants
#constant foBloodPressure = 1
#constant foBodyTemperature = 2


type Level
	title as String
	description as string
	timeMultiplier as Integer // set clock speed at start of level
	focusOn as Integer
endtype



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

type Clock
	hour as Integer
	minute as Integer
	speedMultiplier as Integer
endtype


// ping machine

#constant pmvHeartRate =1
#constant pmvBloodPressure = 2
#constant pmvBodyTemperature = 3

type PingMachine
	value1 as integer
	value2 as integer
endtype

function initPingMachine(level as integer)
	// heartrate, blood pressure for level 1
	// heartrate, body temperature for level 2
endfunction



type UIPingMachine
	pingMachine as PingMachine
endtype


// status UI
#constant edOK 1
#constant edSweating 2
#constant edSuffering 3
#constant edKnackered 4

type UIPlayerStatus
	exhaustionDisplay as integer
	exhaustionLevelDisplay as integer
	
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


type UIShowHints
	showHints as Integer
endtype

// Keycodes
#constant    KEY_BACK         8
#constant    KEY_TAB          9
#constant    KEY_ENTER        13
#constant    KEY_SHIFT        16
#constant    KEY_CONTROL      17
#constant    KEY_ESCAPE       27
#constant    KEY_SPACE        32
#constant    KEY_PAGEUP       33
#constant    KEY_PAGEDOWN     34
#constant    KEY_END          35
#constant    KEY_HOME         36
#constant    KEY_LEFT         37
#constant    KEY_UP           38
#constant    KEY_RIGHT        39
#constant    KEY_DOWN         40
#constant    KEY_INSERT       45
#constant    KEY_DELETE       46
#constant    KEY_0            48
#constant    KEY_1            49
#constant    KEY_2            50
#constant    KEY_3            51
#constant    KEY_4            52
#constant    KEY_5            53
#constant    KEY_6            54
#constant    KEY_7            55
#constant    KEY_8            56
#constant    KEY_9            57
#constant    KEY_A            65
#constant    KEY_B            66
#constant    KEY_C            67
#constant    KEY_D            68
#constant    KEY_E            69
#constant    KEY_F            70
#constant    KEY_G            71
#constant    KEY_H            72
#constant    KEY_I            73
#constant    KEY_J            74
#constant    KEY_K            75
#constant    KEY_L            76
#constant    KEY_M            77
#constant    KEY_N            78
#constant    KEY_O            79
#constant    KEY_P            80
#constant    KEY_Q            81
#constant    KEY_R            82
#constant    KEY_S            83
#constant    KEY_T            84
#constant    KEY_U            85
#constant    KEY_V            86
#constant    KEY_W            87
#constant    KEY_X            88
#constant    KEY_Y            89
#constant    KEY_Z            90
#constant    KEY_F1           112
#constant    KEY_F2           113
#constant    KEY_F3           114
#constant    KEY_F4           115
#constant    KEY_F5           116
#constant    KEY_F6           117
#constant    KEY_F7           118
#constant    KEY_F8           119
#constant    KEY_S1           186    
#constant    KEY_S2           187
#constant    KEY_S3           188
#constant    KEY_S4           189
#constant    KEY_S5           190
#constant    KEY_S6           191
#constant    KEY_S7           192
#constant    KEY_S8           219
#constant    KEY_S9           220
#constant    KEY_S10          221
#constant    KEY_S11          222
#constant    KEY_S12          223