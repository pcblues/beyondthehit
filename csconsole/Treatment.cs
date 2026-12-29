// File: 	Treatment.cs
// Author: 	Mark Osborne
namespace beyondthehit;

internal enum TreatmentTypeType
{
    None,
    Tourniquet,
    Bandage,
    Gauze,
    Antiseptic,
    Antibiotic,
    Defibrillator

}


internal class TreatmentType
{
	internal int RechargeTime { get => rechargeTime; }
	internal int MaxExhaustion { get => maxExhaustion; }
	internal int EffectiveTime { get => effectiveTime; }
	internal int ExhaustsBy { get => exhaustsBy; }
	internal string RechargeAction {get => rechargeAction;}

	internal TreatmentTypeType TreatmentTypeType{get => treatmentTypeType;}
    internal string Title{get => title;}
    internal string Description{get => description;}
    internal string Character { get => character; }
    internal int BodyPartDamage { get => bodyPartDamage; }
    internal bool BleedStopper { get => bleedStopper;}

    int rechargeTime = 0;
    int maxExhaustion = 10000;
    int effectiveTime = 0;
    int exhaustsBy = 0;
    string rechargeAction = "";
    int bodyPartDamage = 0;
    bool bleedStopper = false;


    TreatmentTypeType treatmentTypeType;
    string title;
    string description;
    string character;

    internal TreatmentType()
    {
        treatmentTypeType = TreatmentTypeType.None;
        title = "Unknown";
        description = "Unknown";
        character = "?";
    }
    internal TreatmentType(TreatmentTypeType treatmentType)
    {
        treatmentTypeType = TreatmentTypeType.None;
        title = "Unknown";
        description = "Unknown";
        character = "?";

        if (treatmentType == TreatmentTypeType.Tourniquet)
        {
            treatmentTypeType = TreatmentTypeType.Tourniquet;
            title = "Tourniquet";
            description = "Apply to limbs to cut blood supply.";
            character = TreatmentCharacter.Tourniquet;
			rechargeTime = 0;
            effectiveTime = 5;
            maxExhaustion = 7;
            exhaustsBy = 3;
            bodyPartDamage = 5;
            bleedStopper = true;
			rechargeAction = "Wash";
        }
        else if (treatmentType == TreatmentTypeType.Bandage)
        {
            treatmentTypeType = TreatmentTypeType.Bandage;
            title = "Bandage";
            description = "Apply to limbs (not compound fractures) to prevent blood loss.";
            character = TreatmentCharacter.Bandage;
            rechargeTime = 5;
            effectiveTime = 5;
            maxExhaustion = 10;
			exhaustsBy = 1;
			rechargeAction = "Wash";

        }
        else if (treatmentType == TreatmentTypeType.Gauze)
        {
            treatmentTypeType = TreatmentTypeType.Gauze;
            title = "Gauze and Bandage";
            description = "Apply to stomach and compound fractures to prevent blood loss.";
            character = TreatmentCharacter.Gauze;
            rechargeTime = 3;
            effectiveTime = 5;
            maxExhaustion = 10;
			exhaustsBy = 2;
            rechargeAction = "Disinfect";


        }
        else if (treatmentType == TreatmentTypeType.Antiseptic)
        {
            treatmentTypeType = TreatmentTypeType.Antiseptic;
            title = "Antiseptic";
            description = "Apply to limbs to staunch infection.";
            character = TreatmentCharacter.Antiseptic;
            rechargeTime = 0;
            effectiveTime = 5;
            maxExhaustion = 0;

        }
        else if (treatmentType == TreatmentTypeType.Antibiotic)
        {
            treatmentTypeType = TreatmentTypeType.Antibiotic;
            title = "Antibiotic";
            description = "Apply to stomach to stop infection of whole body.";
            character = TreatmentCharacter.Antibiotics;
            rechargeTime = 0;
            effectiveTime = 5;
            maxExhaustion = 0;

        }
        else if (treatmentType == TreatmentTypeType.Defibrillator)
        {
            treatmentTypeType = TreatmentTypeType.Defibrillator;
            title = "Defibrillator";
            description = "Apply to heart to restart it.";
            character = TreatmentCharacter.Defib;
            rechargeTime = 0;
            effectiveTime = 0;
            maxExhaustion = 15;
            exhaustsBy = 1;
            rechargeAction = "Recharge";

        }
    }
}


internal class Treatment
{

	internal int rechargeTimeLeft = 0;
    internal int effectiveTimeLeft = 0;

    Treatment? lastTreatment;
    internal TreatmentType treatmentType;


    internal Treatment(TreatmentTypeType treatmentTypeType)
    {
        // Set defaults
        // TODO: put limits,descriptions into TreatmentType, e.g. rechargeAction, rechargeTime 
        treatmentType = new TreatmentType(treatmentTypeType);
        if (treatmentTypeType == TreatmentTypeType.Bandage)
        {
            rechargeTimeLeft = 0;
            effectiveTimeLeft = 0;
        }
        else if (treatmentTypeType == TreatmentTypeType.Gauze)
        {
            rechargeTimeLeft = 0;
            effectiveTimeLeft = 0;
        }
        else if (treatmentTypeType == TreatmentTypeType.Tourniquet)
        {
            rechargeTimeLeft = 0;
            effectiveTimeLeft = 0;
        }
        else if (treatmentTypeType == TreatmentTypeType.Antibiotic)
        {
            rechargeTimeLeft = 0;
            effectiveTimeLeft = 0;
        }
        else if (treatmentTypeType == TreatmentTypeType.Antiseptic)
        {
            rechargeTimeLeft = 0;
            effectiveTimeLeft = 0;
        }
        else if (treatmentTypeType == TreatmentTypeType.Defibrillator)
        {
            rechargeTimeLeft = 0;
            effectiveTimeLeft = 0;
        }
    }

    internal void UpdateLast()
    {
        lastTreatment = (Treatment)MemberwiseClone();
    }


    // do we need these if they are carried by player, bodypart, treatmentholder?
    //internal BoardSpace space = new();
    //internal int x = -1;
    //internal int y = -1;


    internal string GetInformationShort(string spacer)
    {
        string information = spacer + treatmentType.Title +
            " (" + treatmentType.Character + ") " +
            treatmentType.Description;
        return information;
    }

    internal string GetInformation(string spacer)
    {
        string information = GetInformationShort(spacer)+ Environment.NewLine;
		// TODO: show information depending on whether treatment is recharged or refilled or not
		information += spacer + spacer +
			$"{treatmentType.RechargeAction} Time: {rechargeTimeLeft}/{treatmentType.RechargeTime}" +
			Environment.NewLine;
		information += spacer + spacer +
			$"Effectiveness Time: {effectiveTimeLeft}/{treatmentType.EffectiveTime}" +
			Environment.NewLine;
		information += spacer + spacer +
			$"Max Exhaustion: {treatmentType.MaxExhaustion}";
        return information;
    }

    internal string GetChangeAmount(int thisAmount, int lastAmount, bool lastNull )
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




