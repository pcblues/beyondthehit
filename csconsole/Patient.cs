// File: Patient.cs
// Author: 	Mark Osborne

using static beyondthehit.BoardCharacter;
namespace beyondthehit;

enum InjuryTypeType
{
    Gash,
    CompoundFracture,
    Puncture,
    HeartCondition,
    INVALID,
}

enum BodyPartType
{
    ArmLeft,
    ArmRight,
    LegLeft,
    LegRight,
    Stomach,
    Heart,
}

enum BrainFunction
{
    Unconscious,
    WillNotSmell,
    WillNotWalk,
    WillNotTalk,
    HeavyBrainDamage,
    Vegetable,
    Dead
}

internal static class PatientConstants
{

    // start values 
    internal static int DefaultBodyTemperature = 37;
    internal static int DefaultBloodPressure = 50;
    internal static BrainFunction DefaultBrainFunction = BrainFunction.Unconscious;
    internal static int DefaultBrainOxygen = 80;
    internal static int DefaultHeartRate = 50;
    internal static bool DefaultHasAntibiotic = false;
    internal static int DefaultAntibioticTimer = 0;
    internal static int DefaultHeartAttackProbability = 10;
    internal static bool DefaultHavingHeartAttack = false;


    // start positions
    internal static int Headx => 5;
    internal static int Heady => 2;
    internal static int ArmLeftx => 4;
    internal static int ArmLefty => 3;
    internal static int LegLeftx => 4;
    internal static int LegLefty => 5;
    internal static int ArmRightx => 6;
    internal static int ArmRighty => 3;
    internal static int LegRightx => 6;
    internal static int LegRighty => 5;
    internal static int Stomachx => 6;
    internal static int Stomachy => 4;
    internal static int Heartx => 4;
    internal static int Hearty => 4;

    // critical values
    internal static int LackOfOxygen = 20;
    internal static int LowBloodPressure = 20;
    internal static int LoseBrainOxygen = 5;

}

internal class Patient
{
    // will allocation be kept while in game?

    internal int bodyTemperature;
    internal int bloodPressure;
    internal BrainFunction brainFunction;
    internal int brainOxygen;
    internal int heartRate;
    internal bool hasAntibiotic;
    internal int antibioticTimer;
    internal int heartAttackProbability;

    internal bool havingHeartAttack;
    internal List<BodyPart> bodyParts = [];

    Patient? lastPatient;

    internal Patient()
    {
        bodyTemperature = PatientConstants.DefaultBodyTemperature;
        bloodPressure = PatientConstants.DefaultBloodPressure;
        brainFunction = PatientConstants.DefaultBrainFunction;
        brainOxygen = PatientConstants.DefaultBrainOxygen;
        heartRate = PatientConstants.DefaultHeartRate;
        hasAntibiotic = PatientConstants.DefaultHasAntibiotic;
        antibioticTimer = PatientConstants.DefaultAntibioticTimer;
        heartAttackProbability = PatientConstants.DefaultHeartAttackProbability;
        havingHeartAttack = PatientConstants.DefaultHavingHeartAttack;

        // Add body parts
        bodyParts.Add(new BodyPart(BodyPartType.ArmLeft));
        bodyParts.Add(new BodyPart(BodyPartType.ArmRight));
        bodyParts.Add(new BodyPart(BodyPartType.LegLeft));
        bodyParts.Add(new BodyPart(BodyPartType.LegRight));
        bodyParts.Add(new BodyPart(BodyPartType.Stomach));
        bodyParts.Add(new BodyPart(BodyPartType.Heart));

    }

    internal void UpdateLast()
    {
        lastPatient = (Patient)MemberwiseClone();
    }

    internal string PatientStatus(GameLevel gameLevel)
    {

        string level1Info = gameLevel == GameLevel.Level1 ?
            "Blood Pressure:           " + bloodPressure.ToString() +
            Helper.GetChangeAmount(
                bloodPressure,
                lastPatient == null ?
                bloodPressure : lastPatient.bloodPressure,
                lastPatient == null) +
             "\n" +
            "Heart Rate:               " + heartRate.ToString() +
            Helper.GetChangeAmount(
                heartRate,
                lastPatient == null ?
                heartRate : lastPatient.heartRate,
                lastPatient == null) +
            "\n" +
            "Heart Attack Probability: " + heartAttackProbability.ToString() +
                 "\n" +
            "Brain Oxygen:             " + brainOxygen.ToString() +
            Helper.GetChangeAmount(
                brainOxygen,
                lastPatient == null ?
                brainOxygen : lastPatient.brainOxygen,
                lastPatient == null) +
            "\n" : "";

        string level2Info = gameLevel == GameLevel.Level2 ?
            "Body Temperature: " + bodyTemperature.ToString() +
            Helper.GetChangeAmount(
                bodyTemperature,
                lastPatient == null ?
                bodyTemperature : lastPatient.bodyTemperature,
                lastPatient == null) +
             "\n" +
            "Has Antibiotic: " + hasAntibiotic.ToString() +
            Helper.GetChangeBool(
                hasAntibiotic,
                lastPatient == null ?
                hasAntibiotic : lastPatient.hasAntibiotic,
                lastPatient == null) + "\n" +
            "Antibiotic Timer: " + antibioticTimer.ToString() + "\n" : "";

        return
            level1Info +
            level2Info +
            "Brain Function:           " + 
            DescribeBrainFunction(brainFunction);

            Helper.GetChangeBrainFunction(
            brainFunction,
            lastPatient == null ?
            brainFunction : lastPatient.brainFunction,
            lastPatient == null);
    }

    internal static string DescribeBrainFunction(BrainFunction brainFunction) =>
        brainFunction switch
    {
        BrainFunction.Unconscious => "Unconscious",
        BrainFunction.WillNotSmell => "Will Not Smell Again",
        BrainFunction.WillNotWalk => "Will Not Walk Again",
        BrainFunction.WillNotTalk => "Will Not Talk Again",
        BrainFunction.HeavyBrainDamage => "Heavily Brain-Damaged",
        BrainFunction.Vegetable => "Persistent Vegetative State",
        BrainFunction.Dead => "Dead",
        _ => throw new ArgumentOutOfRangeException(nameof(brainFunction))
    };

    internal static BrainFunction GetNextBrainFunction(BrainFunction brainFunction) =>
        brainFunction switch
    {
        BrainFunction.Unconscious => BrainFunction.WillNotSmell,
        BrainFunction.WillNotSmell => BrainFunction.WillNotWalk,
        BrainFunction.WillNotWalk => BrainFunction.WillNotTalk,
        BrainFunction.WillNotTalk => BrainFunction.HeavyBrainDamage,
        BrainFunction.HeavyBrainDamage => BrainFunction.Vegetable,
        BrainFunction.Vegetable => BrainFunction.Dead,
        _ => throw new ArgumentOutOfRangeException($"{brainFunction}")
    };



    internal string GetInformation(GameLevel gameLevel)
    {
        string information = "";
        information += PatientStatus(gameLevel) + Environment.NewLine;
        return information;

    }

}


internal class InjuryType
{
    internal int BleedRate { get => bleedRate;}
    internal int InfectionRate { get => infectionRate;}
    internal int InfectionBaseProbability { get => infectionBaseProbability;}
    internal int BleedingBaseProbability { get => bleedingBaseProbability;}
    internal string Description { get => description;}
    internal int UntreatedDamage { get => untreatedDamage; }
    internal int UntreatedInfection { get => untreatedInfection;}


    // note currently same for each type of injury
    int bleedRate = 50;
    int infectionRate = 10;
    int infectionBaseProbability = 10;
    int bleedingBaseProbability = 10;
    string description = "";
    int untreatedDamage = 0;
    int untreatedInfection = 10;


    internal InjuryType(InjuryTypeType injuryType)
    {
        if (injuryType == InjuryTypeType.Gash)
        {
            description = "Gash";
            untreatedDamage = 2;
        }
        else if (injuryType == InjuryTypeType.CompoundFracture)
        {
            description = "Compound Fracture";
            untreatedDamage = 4;
        }
        else if (injuryType == InjuryTypeType.Puncture)
        {
            description = "Puncture";
            untreatedDamage = 3;
        }
        else if (injuryType == InjuryTypeType.HeartCondition)
        {
            description = "Heart Condition";
            untreatedDamage = 10;
        }
        else if (injuryType == InjuryTypeType.INVALID)
        {
            description = "INVALID";
            untreatedDamage = 1000;
        }
    }
}


// TODO Put this in its own file? Maybe justified to be here.
internal class BodyPart
{

    // TODO: should we generate this from a factory later?
    internal BoardSpace space = new()
    {
        spaceType = SpaceType.Empty,
        character = BoardCharacter.Blank,
        description = SpaceDescription.Blank
    };

    internal BodyPartType bodyPartType;
    internal string title;

    internal InjuryType injuryType;
    internal int startx;
    internal int starty;
    internal int health = 50;
    internal bool isAlive = true;
    internal bool isBleeding = true;
    internal bool isTourniqued = false;
    internal bool isInfected = false;
    internal List<Treatment> holding = [];
    internal int holdingCapacity = 1;

    // define the treatments that a body part accepts
    internal List<TreatmentType> holds = [];

    BodyPart? lastBodyPart;


    internal BodyPart(BodyPartType bpType)
    {
        title = "";
        injuryType = new InjuryType(InjuryTypeType.INVALID);

        if (bpType == BodyPartType.Stomach)
        {
            bodyPartType = bpType;
            title = "Stomach";
            injuryType = new InjuryType(InjuryTypeType.Puncture);
            space.character = BoardCharacter.Stomach;
            space.description = title + " - " + injuryType.Description;
            space.spaceType = SpaceType.Stomach;
            startx = PatientConstants.Stomachx;
            starty = PatientConstants.Stomachy;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentTypeType.Antibiotic));

        }
        else if (bpType == BodyPartType.Heart)
        {
            bodyPartType = bpType;
            injuryType = new InjuryType(InjuryTypeType.HeartCondition);
            space.character = BoardCharacter.Heart;
            title = "Heart";
            space.description = title;
            space.spaceType = SpaceType.Heart;
            startx = PatientConstants.Heartx;
            starty = PatientConstants.Hearty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentTypeType.Defibrillator));

        }
        else if (bpType == BodyPartType.ArmLeft)
        {
            bodyPartType = bpType;
            injuryType = new InjuryType(InjuryTypeType.Gash);
            space.character = BoardCharacter.ArmLeft;
            title = "Left Arm";
            space.description = title + " - " + injuryType.Description;
            space.spaceType = SpaceType.ArmLeft;
            startx = PatientConstants.ArmLeftx;
            starty = PatientConstants.ArmLefty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentTypeType.Tourniquet));
            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));
            holds.Add(new TreatmentType(TreatmentTypeType.Antiseptic));

        }
        else if (bpType == BodyPartType.ArmRight)
        {
            bodyPartType = bpType;
            injuryType = new InjuryType(InjuryTypeType.Gash);
            space.character = BoardCharacter.ArmRight;
            title = "Right Arm";
            space.description = title + " - " + injuryType.Description;
            space.spaceType = SpaceType.ArmRight;

            startx = PatientConstants.ArmRightx;
            starty = PatientConstants.ArmRighty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentTypeType.Tourniquet));
            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));
            holds.Add(new TreatmentType(TreatmentTypeType.Antiseptic));

        }
        else if (bpType == BodyPartType.LegLeft)
        {
            bodyPartType = bpType;
            injuryType = new InjuryType(InjuryTypeType.CompoundFracture);
            space.character = BoardCharacter.LegLeft;
            title = "Left Leg";
            space.description = title + " - " + injuryType.Description;
            space.spaceType = SpaceType.LegLeft;
            startx = PatientConstants.LegLeftx;
            starty = PatientConstants.LegLefty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentTypeType.Tourniquet));
            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));
            holds.Add(new TreatmentType(TreatmentTypeType.Antiseptic));

        }
        else if (bpType == BodyPartType.LegRight)
        {
            bodyPartType = bpType;
            injuryType = new InjuryType(InjuryTypeType.Gash);
            space.character = BoardCharacter.LegRight;
            title = "Right Leg";
            space.description = title + " - " + injuryType.Description;
            space.spaceType = SpaceType.LegRight;
            startx = PatientConstants.LegRightx;
            starty = PatientConstants.LegRighty;

            // add treatments body part accepts
            holds.Add(new TreatmentType(TreatmentTypeType.Tourniquet));
            holds.Add(new TreatmentType(TreatmentTypeType.Bandage));
            holds.Add(new TreatmentType(TreatmentTypeType.Gauze));
            holds.Add(new TreatmentType(TreatmentTypeType.Antiseptic));
        }

    }

    internal void UpdateLast()
    {
        lastBodyPart = (BodyPart)MemberwiseClone();
    }

    string BodyPartString(string spacer, GameLevel gameLevel)
    {
        string level1Info = gameLevel == GameLevel.Level1 ?
            spacer + "Is Bleeding: " + isBleeding.ToString() +
                Helper.GetChangeBool(
                isBleeding,
                lastBodyPart == null ?
                isBleeding : lastBodyPart.isBleeding,
                lastBodyPart == null) + "\n" +
            spacer + "Is Tourniqued: " + isTourniqued.ToString() + 
                Helper.GetChangeBool(
                isTourniqued,
                lastBodyPart == null ?
                isTourniqued : lastBodyPart.isTourniqued,
                lastBodyPart == null) + "\n" +
            spacer + "Bleed Rate: " + injuryType.BleedRate.ToString() + "\n" +
            spacer + "Bleeding Base Probability: " +
                injuryType.BleedingBaseProbability.ToString() : "";

        string level2Info = gameLevel == GameLevel.Level2 ?
            spacer + "Is Infected: " + isInfected.ToString() + 
                Helper.GetChangeBool(
                isInfected,
                lastBodyPart == null ?
                isInfected : lastBodyPart.isInfected,
                lastBodyPart == null) + "\n" +
            spacer + "Infection Rate: " + injuryType.InfectionRate.ToString() + "\n" +
            spacer + "Infection Base Probability: " +
                injuryType.InfectionBaseProbability.ToString() : "" ;

        return
            spacer + "Health: " + health.ToString() + "\n" +
            spacer + "Is Alive: " + isAlive.ToString() + "\n" +
            level1Info +
            level2Info;


    }

    internal string GetInformation(string spacer, GameLevel gameLevel)
    {
        string information = "";
        information += space.description +
            " (" + space.character + ")" + Environment.NewLine;
        information += BodyPartString(spacer, gameLevel) ;
        foreach (Treatment treatment in holding)
        {
            information += Environment.NewLine + treatment.GetInformation(spacer);
        }
        information += Environment.NewLine + Environment.NewLine;
        return information;
    }


}


