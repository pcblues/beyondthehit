// File:  	Types.cs
// Author: 	Mark Osborne
namespace beyondthehit;


internal static class KeyCodes {
// Keycodes
internal const int     KEY_BACK         =8;
internal const int     KEY_TAB          =9;
internal const int     KEY_ENTER        =13;
internal const int     KEY_SHIFT        =16;
internal const int     KEY_CONTROL      =17;
internal const int     KEY_ESCAPE       =27;
internal const int     KEY_SPACE        =32;
internal const int     KEY_PAGEUP       =33;
internal const int     KEY_PAGEDOWN     =34;
internal const int     KEY_END          =35;
internal const int     KEY_HOME         =36;
internal const int     KEY_LEFT         =37;
internal const int     KEY_UP           =38;
internal const int     KEY_RIGHT        =39;
internal const int     KEY_DOWN         =40;
internal const int     KEY_INSERT       =45;
internal const int     KEY_DELETE       =46;
internal const int     KEY_DIVIDE       = 47;
internal const int 	   KEY_QMARK 		= 63;
internal const int     KEY_0            =48;
internal const int     KEY_TICK         =96;
internal const int     KEY_1            =49;
internal const int     KEY_2            =50;
internal const int     KEY_3            =51;
internal const int     KEY_4            =52;
internal const int     KEY_5            =53;
internal const int     KEY_6            =54;
internal const int     KEY_7            =55;
internal const int     KEY_8            =56;
internal const int     KEY_9            =57;
internal const int     KEY_A            =97;
internal const int     KEY_B            =98;
internal const int     KEY_C            =99;
internal const int     KEY_D            =100;
internal const int     KEY_E            =101;
internal const int     KEY_F            =102;
internal const int     KEY_G            =103;
internal const int     KEY_H            =104;
internal const int     KEY_I            =105;
internal const int     KEY_J            =106;
internal const int     KEY_K            =107;
internal const int     KEY_L            =108;
internal const int     KEY_M            =109;
internal const int     KEY_N            =110;
internal const int     KEY_O            =111;
internal const int     KEY_P            =112;
internal const int     KEY_Q            =113;
internal const int     KEY_R            =114;
internal const int     KEY_S            =115;
internal const int     KEY_T            =116;
internal const int     KEY_U            =117;
internal const int     KEY_V            =118;
internal const int     KEY_W            =119;
internal const int     KEY_X            =120;
internal const int     KEY_Y            =121;
internal const int     KEY_Z            =122;
internal const int     KEY_F1           =112;
internal const int     KEY_F2           =113;
internal const int     KEY_F3           =114;
internal const int     KEY_F4           =115;
internal const int     KEY_F5           =116;
internal const int     KEY_F6           =117;
internal const int     KEY_F7           =118;
internal const int     KEY_F8           =119;
internal const int     KEY_S1           =186 ;   
internal const int     KEY_S2           =187;
internal const int     KEY_S3           =188;
internal const int     KEY_S4           =189;
internal const int     KEY_S5           =190;
internal const int     KEY_S6           =191;
internal const int     KEY_S7           =192;
internal const int     KEY_S8           =219;
internal const int     KEY_S9           =220;
internal const int     KEY_S10          =221;
internal const int     KEY_S11          =222;
internal const int     KEY_S12          =223;


}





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


