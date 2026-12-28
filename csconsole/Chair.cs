// Chair.cs
// Author: 	Mark Osborne
namespace beyondthehit;

internal static class ChairConstants
{
    // Chair position
    internal static int Chairx => 1;
    internal static int Chairy => 6;

}


internal class Chair
{
    public BoardSpace space;
    public int startx;
    public int starty;
    public string title;
    public string description;
    public int isEmpty;

    internal Chair()
    {
        title = "Chair";
        description = "Sit here to rest";
        space = new BoardSpace()
        {
            spaceType = SpaceType.Chair,
            character = BoardCharacter.Chair,
            description = "Chair"
        };

        startx = ChairConstants.Chairx;
        starty = ChairConstants.Chairy;
        isEmpty = 1;

    }
}



