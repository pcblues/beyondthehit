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
	

internal class Board
{

	BoardSpace[,] bspaces= new BoardSpace[BoardConstants.boardWidth, BoardConstants.boardHeight]; // x, y

	// piecetype - pt
	const int ptTourniquet = 1;
	const int ptBandage = 2;
	const int ptGauze = 3;
	const int ptAntiseptic = 4;
	const int ptAntibiotics = 5;

	// piece and space characters tc - text character
	const string tclegright    = "\\";
	const string tclegleft     = "/";
	const string tcstomach     = "o";
	const string tcarmright    = "-";
	const string tcarmleft     = "-";
	const string tcheart       = "&";
	//const string tcchair       = "h";
	//const string tcmicrowave   = "m";
	//const string tcsink        = "s";
	//const string tcbench   = "=";
	const string tcfloor       = " ";
	const string tcblocked     = ".";
	//const string tctreatment1  = "1";
	//const string tctreatment2  = "2";
	//const string tctreatment3  = "3";
	//const string tctreatment4  = "4";
	const string tcblank       = " ";
	const string tchead        = "@";

	const string tcbandage = "B";
	const string tcgauze = "G";
	const string tctorniquet = "T";
	const string tcantibiotics = "A";
	const string tcantiseptic = "S";


	// static board items
	BoardSpace bsBlock = new BoardSpace {
		spaceType = BoardConstants.stblock,
		character = tcblocked,
		description = "Block"
	};

	BoardSpace bsEmpty = new BoardSpace {
		spaceType = BoardConstants.stempty,
		character = tcblank,
		description = "Blank"
	};

	BoardSpace bsHead = new BoardSpace {
		spaceType = BoardConstants.stempty,
		character = tchead,
		description = "Head"
	};

	internal Board()
	{

	bspaces [1,1] = bsEmpty;
	bspaces [2,1] = bsEmpty;
	bspaces [3,1] = bsEmpty;
	bspaces [4,1] = bsEmpty;
	bspaces [5,1] = bsEmpty;
	bspaces [6,1] = bsEmpty;
	bspaces [7,1] = bsEmpty;
	bspaces [8,1] = bsEmpty;
	bspaces [9,1] = bsEmpty;
	bspaces [10,1]= bsEmpty;
	bspaces [11,1]= bsEmpty;
	
	bspaces [1,1] = bsEmpty;
	bspaces [2,2] = bsEmpty;
	bspaces [3,2] = bsEmpty;
	bspaces [4,2] = bsEmpty;
	bspaces [5,2] = bsEmpty;
	bspaces [6,2] = bsEmpty;
	bspaces [7,2] = bsEmpty;
	bspaces [8,2] = bsEmpty;
	bspaces [9,2] = bsEmpty;
	bspaces [10,2]= bsEmpty;
	bspaces [11,2]= bsEmpty;

	bspaces [1,3] = bsBlock;
	bspaces [2,3] = bsBlock;
	bspaces [3,3] = bsBlock;
	bspaces [4,3] = bsBlock;
	bspaces [5,3] = bsBlock;
	bspaces [6,3] = bsHead;
	bspaces [7,3] = bsBlock;
	bspaces [8,3] = bsBlock;
	bspaces [9,3] = bsBlock;
	bspaces [10,3]= bsBlock;
	bspaces [11,3]= bsBlock;

	bspaces [1,4] = bsBlock;
	bspaces [2,4] = bsBlock;
	bspaces [3,4] = bsEmpty;
	bspaces [4,4] = bsEmpty; 
	bspaces [5,4] = bsBlock;
	bspaces [6,4] = bsBlock;
	bspaces [7,4] = bsBlock;
	bspaces [8,4] = bsEmpty;
	bspaces [9,4] = bsEmpty;
	bspaces [10,4]= bsBlock;
	bspaces [11,4]= bsBlock;

	bspaces [1,5] = bsBlock;
	bspaces [2,5] = bsBlock;
	bspaces [3,5] = bsEmpty;
	bspaces [4,5] = bsEmpty;
	bspaces [5,5] = bsBlock;
	bspaces [6,5] = bsBlock;
	bspaces [7,5] = bsBlock;
	bspaces [8,5] = bsEmpty;
	bspaces [9,5] = bsEmpty;
	bspaces [10,5]= bsBlock;
	bspaces [11,5]= bsBlock;

	bspaces [1,6] = bsBlock;
	bspaces [2,6] = bsBlock;
	bspaces [3,6] = bsEmpty;
	bspaces [4,6] = bsEmpty;
	bspaces [5,6] = bsBlock;
	bspaces [6,6] = bsBlock;
	bspaces [7,6] = bsBlock;
	bspaces [8,6] = bsEmpty;
	bspaces [9,6] = bsEmpty;
	bspaces [10,6]= bsBlock;
	bspaces [11,6]= bsBlock;

	bspaces [1,7] = bsBlock;
	bspaces [2,7] = bsEmpty;
	bspaces [3,7] = bsEmpty;
	bspaces [4,7] = bsEmpty;
	bspaces [5,7] = bsEmpty;
	bspaces [6,7] = bsEmpty;
	bspaces [7,7] = bsEmpty;
	bspaces [8,7] = bsEmpty;
	bspaces [9,7] = bsEmpty;
	bspaces [10,7] =bsBlock;
	bspaces [11,7]= bsBlock;

	bspaces [1,8] = bsBlock;
	bspaces [2,8] = bsBlock;
	bspaces [3,8] = bsBlock;
	bspaces [4,8] = bsBlock;
	bspaces [5,8] = bsBlock;
	bspaces [6,8] = bsBlock;
	bspaces [7,8] = bsBlock;
	bspaces [8,8] = bsBlock;
	bspaces [9,8] = bsBlock;
	bspaces [10,8]= bsBlock;
	bspaces [11,8]= bsBlock;

	}
	
};










