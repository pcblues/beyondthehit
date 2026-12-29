// File: Helper.cs
// Author: 	Mark Osborne

namespace beyondthehit;

internal static class Helper
{
    internal static int Roll100()
    {
        Random rand = new();
        return rand.Next(101);
    }

    internal static string GetChangeAmount(int thisAmount, int lastAmount, bool lastNull )
    {
        /* 
            Usage:
            
            information += GetChangeAmount(
            exhaustion,
            lastPlayer == null ? exhaustion : lastPlayer.exhaustion,
            lastPlayer == null);
         */

        string changeText = "";
        if (!lastNull)
        {
            changeText = " (no change)";
            int change = thisAmount - lastAmount;
            string changeSign = "";
            if (change > 0)
            {
                changeSign = "+";
            }
            if (change != 0)
            {
                changeText = $" ({changeSign}{change})";
            }
        }
        return changeText;
    }
   
}
