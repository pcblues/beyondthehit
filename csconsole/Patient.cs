// File: Patient.cs
// Author: 	Mark Osborne
using System.ComponentModel;
using System.IO.Pipelines;
using System.Numerics;
using System.Xml;
using Microsoft.VisualBasic;

namespace beyondthehit;

internal static class PatientConstants
{

    // injury types - it
    internal const int itGash = 10;
    internal const int itCompoundFracture = 11;
    internal const int itPuncture = 12;
    internal const int itHeartCondition = 13;


    // body part types - bpt
    internal const int bptArmLeft = 1;
    internal const int bptArmRight = 2;
    internal const int bptLegLeft = 3;
    internal const int bptLegRight = 4;
    internal const int bptStomach = 5;
    internal const int bptHeart = 6;


    // start positions
    internal const int spHeadx = 5;
    internal const int spHeady = 2;
    internal const int spArmLeftx = 4;
    internal const int spArmLefty = 3;
    internal const int spLegLeftx = 4;
    internal const int spLegLefty = 5;
    internal const int spArmRightx = 6;
    internal const int spArmRighty = 3;
    internal const int spLegRightx = 6;
    internal const int spLegRighty = 5;
    internal const int spStomachx = 6;
    internal const int spStomachy = 4;
    internal const int spHeartx = 4;
    internal const int spHearty = 4;

}

internal class Patient
{
    // will allocation be kept while in game?

    internal double bodyTemperature;
    internal double bloodPressure;
    internal double brainFunction;
    internal double brainOxygen;
    internal double heartRate;
    internal bool hasAntibiotic;
    internal double antibioticTimer;
    internal bool hasDefib;
    internal double heartAttackProbability;
    internal List<BodyPart> bodyParts = [];

    internal Patient()
    {
        // TODO create constants
        bodyTemperature = 37;
        bloodPressure = 50;
        brainFunction = 80;
        brainOxygen = 80;
        heartRate = 70;
        hasAntibiotic = false;
        antibioticTimer = 0;
        hasDefib = false;
        heartAttackProbability = 10;

        // Add body parts
        bodyParts.Add(new BodyPart(PatientConstants.bptArmLeft));
        bodyParts.Add(new BodyPart(PatientConstants.bptArmRight));
        bodyParts.Add(new BodyPart(PatientConstants.bptLegLeft));
        bodyParts.Add(new BodyPart(PatientConstants.bptLegRight));
        bodyParts.Add(new BodyPart(PatientConstants.bptStomach));
        bodyParts.Add(new BodyPart(PatientConstants.bptHeart));




    }

    internal string PatientStatus()
    {

        return
            "Body Temperature: " + bodyTemperature.ToString() + "\n" +
            "Blood Pressure: " + bloodPressure.ToString() + "\n" +
            "Brain Function: " + brainFunction.ToString() + "\n" +
            "Brain Oxygen: " + brainOxygen.ToString() + "\n" +
            "Heart Rate: " + heartRate.ToString() + "\n" +
            "Has Antibiotic: " + hasAntibiotic.ToString() + "\n" +
            "Antibiotic Timer: " + antibioticTimer.ToString() + "\n" +
            "Has Defib: " + hasDefib.ToString() + "\n" +
            "Heart Attack Probability: " + heartAttackProbability.ToString();
    }
    internal string GetInformation(string spacer)
    {
        string information = "";
        information += PatientStatus() + Environment.NewLine;
        return information;

    }
}


internal class InjuryType
{

    internal int injuryType;
    internal string description="";
    internal double untreatedDamage=0;


    internal InjuryType(int injuryType)
    {
        if (injuryType == PatientConstants.itGash)
        {
		    description = "Gash";
    		untreatedDamage = 2 ;
        }
        else if (injuryType == PatientConstants.itCompoundFracture)
        {
		    description = "Compound Fracture";
    		untreatedDamage = 4 ;
        }
        else if (injuryType == PatientConstants.itPuncture)
        {
		    description = "Puncture";
    		untreatedDamage = 3 ;
        }
        else if (injuryType == PatientConstants.itHeartCondition)
        {
		    description = "Heart Condition";
    		untreatedDamage = 10 ;
        }
    }
}


internal class BodyPart
{
    internal BoardSpace space = new()
    {
        spaceType = BoardConstants.stempty,
        character = BoardConstants.tcblank,
        description = BoardConstants.sdblank
    };

    internal int bodyParttype;
    internal string title;

    internal InjuryType injuryType;
    internal int startx;
    internal int starty;
    internal double health = 50;
    internal bool isAlive = true;
    internal bool isBleeding = true;
    internal bool isTourniqued = false;
    internal bool isInfected = false;
    internal double bleedRate = 50;
    internal double infectionRate = 10;
    internal double infectionBaseProbability = 10;
    internal double bleedingBaseProbability = 10;
    internal List<Treatment> holding = [];
    internal int holdingCapacity = 1;

    // define the treatments that a body part accepts
    internal List<TreatmentType> holds = [];


    string BodyPartString(string spacer)
    {
        return
            spacer + spacer + "Health: " + health.ToString() + "\n" +
            spacer + spacer + "Is Alive: " + isAlive.ToString() + "\n" +
            spacer + spacer + "Is Bleeding: " + isBleeding.ToString() + "\n" +
            spacer + spacer + "Is Tourniqued: " + isTourniqued.ToString() + "\n" +
            spacer + spacer + "Is Infected: " + isInfected.ToString() + "\n" +
            spacer + spacer + "Bleed Rate: " + bleedRate.ToString() + "\n" +
            spacer + spacer + "Infection Rate: " + infectionRate.ToString() + "\n" +
            spacer + spacer + "Infection Base Probability: " + infectionBaseProbability.ToString() + "\n" +
            spacer + spacer + "Bleeding Base Probability: " + bleedingBaseProbability.ToString();
    }

    internal BodyPart(int bpType)
    {


        if (bpType == PatientConstants.bptStomach)
        {
            bodyParttype = bpType;
            title = "Stomach";
            injuryType = new InjuryType(PatientConstants.itPuncture);
            space.character = BoardConstants.tcstomach;
            space.description = title + " - "+injuryType.description;
            space.spaceType = BoardConstants.ststomach;
            startx = PatientConstants.spStomachx;
            starty = PatientConstants.spStomachy;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentConstants.ttAntibiotic));

        }
        else if (bpType == PatientConstants.bptHeart)
        {
            bodyParttype = bpType;
            injuryType = new InjuryType(PatientConstants.itHeartCondition);
            space.character = BoardConstants.tcheart;
            title = "Heart";
            space.description = title;
            space.spaceType = BoardConstants.stheart;
            startx = PatientConstants.spHeartx;
            starty = PatientConstants.spHearty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentConstants.ttDefib));

        }
        else if (bpType == PatientConstants.bptArmLeft)
        {
            bodyParttype = bpType;
            injuryType = new InjuryType(PatientConstants.itGash);
            space.character = BoardConstants.tcarmleft;
            title = "Left Arm";
            space.description = title + " - "+injuryType.description;
            space.spaceType = BoardConstants.starmLeft;
            startx = PatientConstants.spArmLeftx;
            starty = PatientConstants.spArmLefty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentConstants.ttTourniquet));
            holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
            holds.Add(new TreatmentType(TreatmentConstants.ttGauze));
            holds.Add(new TreatmentType(TreatmentConstants.ttAntiseptic));

        }
        else if (bpType == PatientConstants.bptArmRight)
        {
            bodyParttype = bpType;
            injuryType = new InjuryType(PatientConstants.itGash);
            space.character = BoardConstants.tcarmright;
            title = "Right Arm";
            space.description = title + " - "+injuryType.description;
            space.spaceType = BoardConstants.starmRight;

            startx = PatientConstants.spArmRightx;
            starty = PatientConstants.spArmRighty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentConstants.ttTourniquet));
            holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
            holds.Add(new TreatmentType(TreatmentConstants.ttGauze));
            holds.Add(new TreatmentType(TreatmentConstants.ttAntiseptic));

        }
        else if (bpType == PatientConstants.bptLegLeft)
        {
            bodyParttype = bpType;
            injuryType = new InjuryType(PatientConstants.itCompoundFracture);
            space.character = BoardConstants.tclegleft;
            title = "Left Leg";
            space.description = title + " - "+injuryType.description;
            space.spaceType = BoardConstants.stlegLeft;
            startx = PatientConstants.spLegLeftx;
            starty = PatientConstants.spLegLefty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentConstants.ttTourniquet));
            holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
            holds.Add(new TreatmentType(TreatmentConstants.ttGauze));
            holds.Add(new TreatmentType(TreatmentConstants.ttAntiseptic));

        }
        else if (bpType == PatientConstants.bptLegRight)
        {
            bodyParttype = bpType;
            injuryType = new InjuryType(PatientConstants.itGash);
            space.character = BoardConstants.tclegright;
            title = "Right Leg";
            space.description = title + " - "+injuryType.description;
            space.spaceType = BoardConstants.stlegRight;
            startx = PatientConstants.spLegRightx;
            starty = PatientConstants.spLegRighty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentConstants.ttTourniquet));
            holds.Add(new TreatmentType(TreatmentConstants.ttBandage));
            holds.Add(new TreatmentType(TreatmentConstants.ttGauze));
            holds.Add(new TreatmentType(TreatmentConstants.ttAntiseptic));
        }

    }
    internal string GetInformation(string spacer)
    {
        string information = "";
        information += spacer + space.description +
            " (" + space.character + ")" + Environment.NewLine;
        information += BodyPartString(spacer) + Environment.NewLine;
        foreach (Treatment treatment in holding)
        {
            information += treatment.GetInformation(spacer + spacer);
        }
        information += Environment.NewLine;
        return information;
    }


}


