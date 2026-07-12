// File: Board.cs
// Author: 	Mark Osborne
namespace beyondthehit;


internal static class BoardConstants
{
	internal const int boardWidth=11;
	internal const int boardHeight=8;

	// spacetype - st
	internal const int stplayer = 1;
	internal const int starmLeft =2;
	internal const int starmRight =3;
	internal const int stlegLeft =4;
	internal const int stlegRight =5;
	internal const int ststomach =6;
	internal const int stheart = 7;
	internal const int sttreatment1 =8;
	internal const int sttreatment2 =9;
	internal const int sttreatment3 =10;
	internal const int sttreatment4 =11;
	internal const int stbench =12;
	internal const int stchair =13;
	internal const int stmicrowave =14;
	internal const int stsink =15;
	internal const int stblock =16;
	internal const int stempty =17;

	// piecetype - pt
	internal const int ptTourniquet = 1;
	internal const int ptBandage = 2;
	internal const int ptGauze = 3;
	internal const int ptAntiseptic = 4;
	internal const int ptAntibiotics = 5;

	// piece and space characters tc - text character
	internal const string tclegright    = "\\";
	internal const string tclegleft     = "/";
	internal const string tcstomach     = "o";
	internal const string tcarmright    = "-";
	internal const string tcarmleft     = "-";
	internal const string tcheart       = "&";
	//internal const string tcchair       = "h";
	//internal const string tcmicrowave   = "m";
	//internal const string tcsink        = "s";
	//internal const string tcbench   = "=";
	internal const string tcfloor       = " ";
	internal const string tcblocked     = ".";
	//internal const string tctreatment1  = "1";
	//internal const string tctreatment2  = "2";
	//internal const string tctreatment3  = "3";
	//internal const string tctreatment4  = "4";
	internal const string tcblank       = " ";
	internal const string tchead        = "@";

	internal const string tcbandage = "B";
	internal const string tcgauze = "G";
	internal const string tctorniquet = "T";
	internal const string tcantibiotics = "A";
	internal const string tcantiseptic = "S";

	// static board items
	readonly static BoardSpace bsBlock = new BoardSpace {
		spaceType = BoardConstants.stblock,
		character = BoardConstants.tcblocked,
		description = "Block"
	};

	readonly static BoardSpace bsHead = new BoardSpace {
		spaceType = BoardConstants.stempty,
		character = BoardConstants.tchead,
		description = "Head"
	};
    readonly static BoardSpace bsEmpty = new BoardSpace {
		spaceType = BoardConstants.stempty,
		character = BoardConstants.tcblank,
		description = "Blank"
	};
}

// Board Space
internal class BoardSpace
{
	internal int spaceType;
	internal required string character;
	internal required string description;

}
	

class Board
{

	BoardSpace[,] bspaces= new BoardSpace[BoardConstants.boardWidth, BoardConstants.boardHeight]; // x, y


};





