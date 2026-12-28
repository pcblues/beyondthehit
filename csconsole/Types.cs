// File:  	Types.cs
// Author: 	Mark Osborne
namespace beyondthehit;


internal static class KeyCodes {
// Keycodes
internal static int     KEY_BACK         => 8;
internal static int     KEY_TAB          => 9;
internal static int     KEY_ENTER        => 13;
internal static int     KEY_SHIFT        => 16;
internal static int     KEY_CONTROL      => 17;
internal static int     KEY_ESCAPE       => 27;
internal static int     KEY_SPACE        => 32;
internal static int     KEY_PAGEUP       => 33;
internal static int     KEY_PAGEDOWN     => 34;
internal static int     KEY_END          => 35;
internal static int     KEY_HOME         => 36;
internal static int     KEY_LEFT         => 37;
internal static int     KEY_UP           => 38;
internal static int     KEY_RIGHT        => 39;
internal static int     KEY_DOWN         => 40;
internal static int     KEY_INSERT       => 45;
internal static int     KEY_DELETE       => 46;
internal static int     KEY_DIVIDE       =>  47;
internal static int 	   KEY_QMARK 		=>  63;
internal static int     KEY_0            => 48;
internal static int     KEY_TICK         => 96;
internal static int     KEY_1            => 49;
internal static int     KEY_2            => 50;
internal static int     KEY_3            => 51;
internal static int     KEY_4            => 52;
internal static int     KEY_5            => 53;
internal static int     KEY_6            => 54;
internal static int     KEY_7            => 55;
internal static int     KEY_8            => 56;
internal static int     KEY_9            => 57;
internal static int     KEY_A            => 97;
internal static int     KEY_B            => 98;
internal static int     KEY_C            => 99;
internal static int     KEY_D            => 100;
internal static int     KEY_E            => 101;
internal static int     KEY_F            => 102;
internal static int     KEY_G            => 103;
internal static int     KEY_H            => 104;
internal static int     KEY_I            => 105;
internal static int     KEY_J            => 106;
internal static int     KEY_K            => 107;
internal static int     KEY_L            => 108;
internal static int     KEY_M            => 109;
internal static int     KEY_N            => 110;
internal static int     KEY_O            => 111;
internal static int     KEY_P            => 112;
internal static int     KEY_Q            => 113;
internal static int     KEY_R            => 114;
internal static int     KEY_S            => 115;
internal static int     KEY_T            => 116;
internal static int     KEY_U            => 117;
internal static int     KEY_V            => 118;
internal static int     KEY_W            => 119;
internal static int     KEY_X            => 120;
internal static int     KEY_Y            => 121;
internal static int     KEY_Z            => 122;
internal static int     KEY_F1           => 112;
internal static int     KEY_F2           => 113;
internal static int     KEY_F3           => 114;
internal static int     KEY_F4           => 115;
internal static int     KEY_F5           => 116;
internal static int     KEY_F6           => 117;
internal static int     KEY_F7           => 118;
internal static int     KEY_F8           => 119;
internal static int     KEY_S1           => 186 ;
internal static int     KEY_S2           => 187;
internal static int     KEY_S3           => 188;
internal static int     KEY_S4           => 189;
internal static int     KEY_S5           => 190;
internal static int     KEY_S6           => 191;
internal static int     KEY_S7           => 192;
internal static int     KEY_S8           => 219;
internal static int     KEY_S9           => 220;
internal static int     KEY_S10          => 221;
internal static int     KEY_S11          => 222;
internal static int     KEY_S12          => 223;


}




// TODO: Use when Level 1 working and bringing in Level 2?
internal class Level {
	// level constants
	const int foBloodPressure = 1;
	const int foBodyTemperature = 2;
	internal readonly string title = "NO TITLE";
	internal string description = "?";

	internal int timeMultiplier = 0;// set clock speed at start of level

	internal int focusOn = 0;

	Level() {

	}

}




internal class  Clock{
	internal int hour =0;
	internal int minute =0;
	internal int speedMultiplier= 0;

}


// ping machine

// TODO: The Ping Machine may be used later to provide information to the user interface
internal class  PingMachine{
	internal const int  pmvHeartRate =1;
	internal const int  pmvBloodPressure = 2;
	internal const int  pmvBodyTemperature = 3;
	internal int value1 = 0;
	internal int value2 = 0;
	internal PingMachine(){
	// heartrate, blood pressure for level 1
	// heartrate, body temperature for level 2

	}
}

internal class  UIPingMachine{
	internal PingMachine pingMachine;
	internal UIPingMachine() {
		pingMachine = new();

	}

}

internal class  UIPlayerStatus {
	// status UI
	internal const int  edOK = 1;
	internal const int  edSweating = 2;
	internal const int  edSuffering = 3;
	internal const int  edKnackered = 4;

	internal int exhaustionDisplay = 0;
	internal int exhaustionLevelDisplay = 0;

}


internal class  UIPlayer{
	internal Player player = new();

}


internal class  UIPatientStatus{
	internal Patient patient = new();
}


internal class  UIPatient{
	internal Patient patient = new();
}


internal class  UITreatmentTablePosition{
	//internal Treatment treatment = new();
}

internal class  UIChair{
	//chair as Chair
	internal int chair = 0 ;
}

internal class  UIClock{
	internal Clock clock = new();
}


internal class UIShowHints{
	internal bool showHints = false;

}


