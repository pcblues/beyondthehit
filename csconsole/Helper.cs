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
            
            information += Helper.GetChangeAmount(
            exhaustion,
            lastPlayer == null ?
            exhaustion : lastPlayer.exhaustion,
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

    
    internal static string GetChangeBrainFunction(BrainFunction thisAmount, BrainFunction lastAmount, bool lastNull )
    {
        /* 
            Usage:
            
            information += Helper.GetChangeAmount(
            exhaustion,
            lastPlayer == null ?
            exhaustion : lastPlayer.exhaustion,
            lastPlayer == null);
         */

        string changeText = "";
        if (!lastNull)
        {
            changeText = " (no change)";
            int change = (int)thisAmount - (int)lastAmount;
            if (change != 0)
            {
                changeText = " " + Patient.DescribeBrainFunction(lastAmount) + " -> " +
                Patient.DescribeBrainFunction(thisAmount);
            }
        }
        return changeText;
    }

    internal static string GetChangeBool(bool thisAmount, bool lastAmount, bool lastNull )
    {
        /* 
            Usage:
            
            information += Helper.GetChangeAmount(
            exhaustion,
            lastPlayer == null ?
            exhaustion : lastPlayer.exhaustion,
            lastPlayer == null);
         */

        string changeText = "";
        if (!lastNull)
        {
            changeText = " (no change)";
            if (thisAmount != lastAmount)
            {
                if (thisAmount)
                {
                    changeText = " (False -> True)";
                }
                else
                {
                    changeText = " (True -> False)";
                }
            }
        }
        return changeText;
    }

}
