// File: Board.cs
// Author: 	Mark Osborne
namespace beyondthehit;

enum SpaceType
{
    INVALID,
    Player,
    ArmLeft,
    ArmRight,
    LegLeft,
    LegRight,
    Stomach,
    Heart,
    Treatment1,
    Treatment2,
    Treatment3,
    Treatment4,
    Bench,
    Chair,
    Microwave,
    Sink,
    Block,
    Empty

}

internal static class SpaceDescription
{
    internal static string Block => "Wall";
    internal static string Blank => "Floor";
    internal static string Head => "Head";
}

internal static class BoardCharacter
{
    internal static string INVALID => "?";
    internal static string LegRight => "\\";
    internal static string LegLeft => "/";
    internal static string Stomach => "o";
    internal static string ArmRight => "-";
    internal static string ArmLeft => "-";
    internal static string Heart => "&";
    internal static string Chair => "h";
    internal static string Microwave => "m";
    internal static string Sink => "s";
    internal static string Bench => "=";
    internal static string Floor => " ";
    internal static string Blocked => ".";
    internal static string Treatment1 => "1";
    internal static string Treatment2 => "2";
    internal static string Treatment3 => "3";
    internal static string Treatment4 => "4";
    internal static string Blank => " ";
    internal static string Head => "@";
}

internal static class TreatmentCharacter
{
    internal static string Bandage => "B";
    internal static string Gauze => "G";
    internal static string Tourniquet => "T";
    internal static string Antibiotics => "A";
    internal static string Antiseptic => "S";
    internal static string Defib => "D";
}

internal static class PlayerCharacter
{
    internal static string PlayerUp => "^";
    internal static string PlayerDown => "v";
    internal static string PlayerLeft => "<";
    internal static string PlayerRight => ">";
}

internal static class BoardConstants
{
    internal static int Width => 11;
    internal static int Height => 8;

    internal static string DescriptionInvalid = "INVALID";

    // static board items
    // TODO: Make these factories later?
    internal static BoardSpace bsBlock = new()
    {
        spaceType = SpaceType.Block,
        character = BoardCharacter.Blocked,
        description = SpaceDescription.Block
    };

    internal static BoardSpace bsHead = new()
    {
        spaceType = SpaceType.Empty,
        character = BoardCharacter.Head,
        description = SpaceDescription.Head
    };
    internal static BoardSpace bsEmpty = new()
    {
        spaceType = SpaceType.Empty,
        character = BoardCharacter.Blank,
        description = SpaceDescription.Blank
    };
}

// Board Space
internal class BoardSpace
{
    internal SpaceType spaceType = SpaceType.INVALID;
    internal string character = BoardCharacter.INVALID;
    internal string description = BoardConstants.DescriptionInvalid;

    internal BoardSpace()
    {
    }

}


internal class Board
{

    internal BoardSpace[,] bspaces = new BoardSpace[BoardConstants.Width, BoardConstants.Height]; // x, y



    internal Board()
    {

        bspaces[0, 0] = BoardConstants.bsEmpty;
        bspaces[1, 0] = BoardConstants.bsEmpty;
        bspaces[2, 0] = BoardConstants.bsEmpty;
        bspaces[3, 0] = BoardConstants.bsEmpty;
        bspaces[4, 0] = BoardConstants.bsEmpty;
        bspaces[5, 0] = BoardConstants.bsEmpty;
        bspaces[6, 0] = BoardConstants.bsEmpty;
        bspaces[7, 0] = BoardConstants.bsEmpty;
        bspaces[8, 0] = BoardConstants.bsEmpty;
        bspaces[9, 0] = BoardConstants.bsEmpty;
        bspaces[10, 0] = BoardConstants.bsEmpty;

        bspaces[0, 1] = BoardConstants.bsEmpty;
        bspaces[1, 1] = BoardConstants.bsEmpty;
        bspaces[2, 1] = BoardConstants.bsEmpty;
        bspaces[3, 1] = BoardConstants.bsEmpty;
        bspaces[4, 1] = BoardConstants.bsEmpty;
        bspaces[5, 1] = BoardConstants.bsEmpty;
        bspaces[6, 1] = BoardConstants.bsEmpty;
        bspaces[7, 1] = BoardConstants.bsEmpty;
        bspaces[8, 1] = BoardConstants.bsEmpty;
        bspaces[9, 1] = BoardConstants.bsEmpty;
        bspaces[10, 1] = BoardConstants.bsEmpty;

        bspaces[0, 2] = BoardConstants.bsBlock;
        bspaces[1, 2] = BoardConstants.bsBlock;
        bspaces[2, 2] = BoardConstants.bsBlock;
        bspaces[3, 2] = BoardConstants.bsBlock;
        bspaces[4, 2] = BoardConstants.bsBlock;
        bspaces[5, 2] = BoardConstants.bsHead;
        bspaces[6, 2] = BoardConstants.bsBlock;
        bspaces[7, 2] = BoardConstants.bsBlock;
        bspaces[8, 2] = BoardConstants.bsBlock;
        bspaces[9, 2] = BoardConstants.bsBlock;
        bspaces[10, 2] = BoardConstants.bsBlock;

        bspaces[0, 3] = BoardConstants.bsBlock;
        bspaces[1, 3] = BoardConstants.bsBlock;
        bspaces[2, 3] = BoardConstants.bsEmpty;
        bspaces[3, 3] = BoardConstants.bsEmpty;
        bspaces[4, 3] = BoardConstants.bsBlock;
        bspaces[5, 3] = BoardConstants.bsBlock;
        bspaces[6, 3] = BoardConstants.bsBlock;
        bspaces[7, 3] = BoardConstants.bsEmpty;
        bspaces[8, 3] = BoardConstants.bsEmpty;
        bspaces[9, 3] = BoardConstants.bsBlock;
        bspaces[10, 3] = BoardConstants.bsBlock;

        bspaces[0, 4] = BoardConstants.bsBlock;
        bspaces[1, 4] = BoardConstants.bsBlock;
        bspaces[2, 4] = BoardConstants.bsEmpty;
        bspaces[3, 4] = BoardConstants.bsEmpty;
        bspaces[4, 4] = BoardConstants.bsBlock;
        bspaces[5, 4] = BoardConstants.bsBlock;
        bspaces[6, 4] = BoardConstants.bsBlock;
        bspaces[7, 4] = BoardConstants.bsEmpty;
        bspaces[8, 4] = BoardConstants.bsEmpty;
        bspaces[9, 4] = BoardConstants.bsBlock;
        bspaces[10, 4] = BoardConstants.bsBlock;

        bspaces[0, 5] = BoardConstants.bsBlock;
        bspaces[1, 5] = BoardConstants.bsBlock;
        bspaces[2, 5] = BoardConstants.bsEmpty;
        bspaces[3, 5] = BoardConstants.bsEmpty;
        bspaces[4, 5] = BoardConstants.bsBlock;
        bspaces[5, 5] = BoardConstants.bsBlock;
        bspaces[6, 5] = BoardConstants.bsBlock;
        bspaces[7, 5] = BoardConstants.bsEmpty;
        bspaces[8, 5] = BoardConstants.bsEmpty;
        bspaces[9, 5] = BoardConstants.bsBlock;
        bspaces[10, 5] = BoardConstants.bsBlock;

        bspaces[0, 6] = BoardConstants.bsBlock;
        bspaces[1, 6] = BoardConstants.bsEmpty;
        bspaces[2, 6] = BoardConstants.bsEmpty;
        bspaces[3, 6] = BoardConstants.bsEmpty;
        bspaces[4, 6] = BoardConstants.bsEmpty;
        bspaces[5, 6] = BoardConstants.bsEmpty;
        bspaces[6, 6] = BoardConstants.bsEmpty;
        bspaces[7, 6] = BoardConstants.bsEmpty;
        bspaces[8, 6] = BoardConstants.bsEmpty;
        bspaces[9, 6] = BoardConstants.bsBlock;
        bspaces[10, 6] = BoardConstants.bsBlock;

        bspaces[0, 7] = BoardConstants.bsBlock;
        bspaces[1, 7] = BoardConstants.bsBlock;
        bspaces[2, 7] = BoardConstants.bsBlock;
        bspaces[3, 7] = BoardConstants.bsBlock;
        bspaces[4, 7] = BoardConstants.bsBlock;
        bspaces[5, 7] = BoardConstants.bsBlock;
        bspaces[6, 7] = BoardConstants.bsBlock;
        bspaces[7, 7] = BoardConstants.bsBlock;
        bspaces[8, 7] = BoardConstants.bsBlock;
        bspaces[9, 7] = BoardConstants.bsBlock;
        bspaces[10, 7] = BoardConstants.bsBlock;

    }

};










