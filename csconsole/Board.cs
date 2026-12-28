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
    internal static string Torniquet => "T";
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


    // static board items
    internal BoardSpace bsBlock = new()
    {
        spaceType = SpaceType.Block,
        character = BoardCharacter.Blocked,
        description = SpaceDescription.Block
    };

    internal BoardSpace bsEmpty = new()
    {
        spaceType = SpaceType.Empty,
        character = BoardCharacter.Blank,
        description = SpaceDescription.Blank
    };

    internal BoardSpace bsHead = new()
    {
        spaceType = SpaceType.Empty,
        character = BoardCharacter.Head,
        description = SpaceDescription.Head
    };

    internal Board()
    {

        bspaces[0, 0] = bsEmpty;
        bspaces[1, 0] = bsEmpty;
        bspaces[2, 0] = bsEmpty;
        bspaces[3, 0] = bsEmpty;
        bspaces[4, 0] = bsEmpty;
        bspaces[5, 0] = bsEmpty;
        bspaces[6, 0] = bsEmpty;
        bspaces[7, 0] = bsEmpty;
        bspaces[8, 0] = bsEmpty;
        bspaces[9, 0] = bsEmpty;
        bspaces[10, 0] = bsEmpty;

        bspaces[0, 1] = bsEmpty;
        bspaces[1, 1] = bsEmpty;
        bspaces[2, 1] = bsEmpty;
        bspaces[3, 1] = bsEmpty;
        bspaces[4, 1] = bsEmpty;
        bspaces[5, 1] = bsEmpty;
        bspaces[6, 1] = bsEmpty;
        bspaces[7, 1] = bsEmpty;
        bspaces[8, 1] = bsEmpty;
        bspaces[9, 1] = bsEmpty;
        bspaces[10, 1] = bsEmpty;

        bspaces[0, 2] = bsBlock;
        bspaces[1, 2] = bsBlock;
        bspaces[2, 2] = bsBlock;
        bspaces[3, 2] = bsBlock;
        bspaces[4, 2] = bsBlock;
        bspaces[5, 2] = bsHead;
        bspaces[6, 2] = bsBlock;
        bspaces[7, 2] = bsBlock;
        bspaces[8, 2] = bsBlock;
        bspaces[9, 2] = bsBlock;
        bspaces[10, 2] = bsBlock;

        bspaces[0, 3] = bsBlock;
        bspaces[1, 3] = bsBlock;
        bspaces[2, 3] = bsEmpty;
        bspaces[3, 3] = bsEmpty;
        bspaces[4, 3] = bsBlock;
        bspaces[5, 3] = bsBlock;
        bspaces[6, 3] = bsBlock;
        bspaces[7, 3] = bsEmpty;
        bspaces[8, 3] = bsEmpty;
        bspaces[9, 3] = bsBlock;
        bspaces[10, 3] = bsBlock;

        bspaces[0, 4] = bsBlock;
        bspaces[1, 4] = bsBlock;
        bspaces[2, 4] = bsEmpty;
        bspaces[3, 4] = bsEmpty;
        bspaces[4, 4] = bsBlock;
        bspaces[5, 4] = bsBlock;
        bspaces[6, 4] = bsBlock;
        bspaces[7, 4] = bsEmpty;
        bspaces[8, 4] = bsEmpty;
        bspaces[9, 4] = bsBlock;
        bspaces[10, 4] = bsBlock;

        bspaces[0, 5] = bsBlock;
        bspaces[1, 5] = bsBlock;
        bspaces[2, 5] = bsEmpty;
        bspaces[3, 5] = bsEmpty;
        bspaces[4, 5] = bsBlock;
        bspaces[5, 5] = bsBlock;
        bspaces[6, 5] = bsBlock;
        bspaces[7, 5] = bsEmpty;
        bspaces[8, 5] = bsEmpty;
        bspaces[9, 5] = bsBlock;
        bspaces[10, 5] = bsBlock;

        bspaces[0, 6] = bsBlock;
        bspaces[1, 6] = bsEmpty;
        bspaces[2, 6] = bsEmpty;
        bspaces[3, 6] = bsEmpty;
        bspaces[4, 6] = bsEmpty;
        bspaces[5, 6] = bsEmpty;
        bspaces[6, 6] = bsEmpty;
        bspaces[7, 6] = bsEmpty;
        bspaces[8, 6] = bsEmpty;
        bspaces[9, 6] = bsBlock;
        bspaces[10, 6] = bsBlock;

        bspaces[0, 7] = bsBlock;
        bspaces[1, 7] = bsBlock;
        bspaces[2, 7] = bsBlock;
        bspaces[3, 7] = bsBlock;
        bspaces[4, 7] = bsBlock;
        bspaces[5, 7] = bsBlock;
        bspaces[6, 7] = bsBlock;
        bspaces[7, 7] = bsBlock;
        bspaces[8, 7] = bsBlock;
        bspaces[9, 7] = bsBlock;
        bspaces[10, 7] = bsBlock;

    }

};










