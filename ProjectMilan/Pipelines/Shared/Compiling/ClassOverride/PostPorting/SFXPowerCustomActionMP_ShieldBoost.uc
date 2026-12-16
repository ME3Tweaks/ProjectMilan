// Source: LE3, Volus_Sentinel_MP
// Initial decompilation: 9/7/2024 5:09:42 PM
// MILAN CHANGE - 12/15/2026 - Mgamerz
// Count the instant boost toward the caster's support points
Class SFXPowerCustomActionMP_ShieldBoost extends SFXPowerCustomAction
    config(Game);

var config SFXPowerCustomActionBase.PowerData ShieldBoost;
var config SFXPowerCustomActionBase.PowerData RestorePerSecond;
var config SFXPowerCustomActionBase.PowerData RestoreDuration;
var config float Evolve_ImpactRadius;
var config float Evolve_ShieldBoost1;
var config float Evolve_RechargeSpeed;
var config float Evolve_ShieldRegen;
var config float Evolve_ShieldRegenDuration;
var config float Evolve_ShieldBoost2;
var config float Evolve_DamageReduction;
var config float Evolve_DamageReductionDuration;
var config float Evolve_MaxDamageReduction;
var config float Evolve_RestoreDurationBonus;
var config float HiddenImmunityDuration;
var RvrClientEffectInterface CE_HealCrust;
var RvrClientEffectInterface CE_HealBubble;

public function bool OnImpact(Actor.EPowerResistance Resistance, Actor oImpacted, int nPreviouslyImpacted, Object.Vector HitLocation, Object.Vector HitNormal)
{
    local SFXPawn oPawn;
    local SFXShield_Base Shields;
    local RvrClientEffectInterface.RvrClientEffectTarget CETarget;
    local SFXModule_GameEffectManager Manager;
    local SFXGameEffect_CappedDamageReduction oEffect;
    // MILAN CHANGE - 12/15/2026 - Mgamerz
    local SFXGameEffect_ShieldBoostRestore oRestore;
    local float OldShields;
    // END MILAN CHANGE
    
    oPawn = SFXPawn(oImpacted);
    if (oPawn == None || oPawn.IsHostile(m_oPawn))
    {
        return FALSE;
    }
    // MILAN CHANGE - 12/15/2026 - Mgamerz
    // Do not put shields on downed players (would give score you should not get)
    if (oPawn.IsInState('Downed', ))
    {
        return FALSE;
    }
    // END MILAN CHANGE
    Shields = oPawn.GetShields();
    if (Shields == None)
    {
        return FALSE;
    }
    // MILAN CHANGE - 12/15/2026 - Mgamerz
    OldShields = Shields.GetCurrentShields();
    // END MILAN CHANGE
    if (Shields.GetMaxShields() - Shields.GetCurrentShields() > float(0))
    {
        Shields.SetCurrentShields(FMin(Shields.GetCurrentShields() + ShieldBoost.CurrentValue, Shields.GetMaxShields()));
    }
    if (!oPawn.bIsStealthed)
    {
        CETarget.Instigator = oPawn;
        CETarget.SpawnValue.X = RestoreDuration.CurrentValue;
        Class'RvrClientEffectManager'.static.GetClientEffectManager().PlayOnTarget(CE_HealCrust, CETarget);
    }
    Manager = oPawn.GetModule(Class'SFXModule_GameEffectManager');
    if (Manager == None)
    {
        return FALSE;
    }
    Manager.RemoveEffectsByCategory(Name);
    // MILAN CHANGE - 12/15/2026 - Mgamerz
    oRestore = SFXGameEffect_ShieldBoostRestore(Manager.CreateAndApplyEffect(Class'SFXGameEffect_ShieldBoostRestore', Name, RestoreDuration.CurrentValue, 1, RestorePerSecond.CurrentValue, m_oPawn.Controller));
    if (oRestore != None)
    {
        oRestore.AddSupportShields(OldShields, Shields.GetCurrentShields(), Shields.GetMaxShields());
    }
    // END MILAN CHANGE
    if (IsEvolvedWithChoice(3))
    {
        Manager.CreateAndApplyEffect(Class'SFXGameEffect_ShieldRegenBonus', Name, Evolve_ShieldRegenDuration, 1, -Evolve_ShieldRegen, m_oPawn.Controller);
    }
    if (IsEvolvedWithChoice(5))
    {
        oEffect = SFXGameEffect_CappedDamageReduction(Manager.CreateEffect(Class'SFXGameEffect_CappedDamageReduction', Name, Evolve_DamageReductionDuration, 1, -Evolve_DamageReduction, m_oPawn.Controller));
        if (oEffect != None)
        {
            oEffect.MinDamageReduction = 1.0 - Evolve_MaxDamageReduction;
            oEffect.OnApplied();
        }
    }
    return TRUE;
}
public function ApplyBonus(Name Parameter, SFXGameEffect Bonus, optional bool bRemove = FALSE)
{
    Super.ApplyBonus(Parameter, Bonus, bRemove);
    switch (Parameter)
    {
        case 'ShieldBoost':
            ApplyBonusToParameter(ShieldBoost, Bonus, bRemove);
            ApplyBonusToParameter(RestorePerSecond, Bonus, bRemove);
            break;
        case 'Damage':
            ApplyBonusToParameter(ShieldBoost, Bonus, bRemove);
            break;
        default:
    }
}
public function EvolvePower(SFXPowerCustomActionBase.EEvolveChoice choice)
{
    Super(SFXPowerCustomActionBase).EvolvePower(choice);
    switch (choice)
    {
        case EEvolveChoice.EvolveChoice1:
            AddEvolvedRankBonus(ImpactRadius, Evolve_ImpactRadius);
            break;
        case EEvolveChoice.EvolveChoice2:
            AddEvolvedRankBonus(ShieldBoost, Evolve_ShieldBoost1);
            AddEvolvedRankBonus(RestorePerSecond, Evolve_ShieldBoost1);
            break;
        case EEvolveChoice.EvolveChoice3:
            AddEvolvedRankBonus(CooldownTime, Evolve_RechargeSpeed);
            break;
        case EEvolveChoice.EvolveChoice4:
            break;
        case EEvolveChoice.EvolveChoice5:
            AddEvolvedRankBonus(RestoreDuration, Evolve_RestoreDurationBonus);
            break;
        case EEvolveChoice.EvolveChoice6:
            AddEvolvedRankBonus(ShieldBoost, Evolve_ShieldBoost2);
            AddEvolvedRankBonus(RestorePerSecond, Evolve_ShieldBoost2);
            break;
        default:
    }
    RecalculateAllPowerInfo();
}
public function PopulatePowerStatBarEvolves()
{
    PowerStatBars.Length = 5;
    PowerStatBars[0].Data = SFXPawn_Henchman(m_oPawn) == None ? CooldownTime : HenchmanCooldownTime;
    PowerStatBars[0].srDisplayTotalToken = StatBarToken_Time;
    PowerStatBars[0].srStatBarDisplayTitle = StatBarTitle_Cooldown;
    PowerStatBars[0].EvolvedBonuses[2] = Evolve_RechargeSpeed;
    PowerStatBars[1].Data = ImpactRadius;
    PowerStatBars[1].Formula = EPowerStatBarFormula.EPowerStatBarFormula_Distance;
    PowerStatBars[1].srDisplayTotalToken = StatBarToken_Distance;
    PowerStatBars[1].srStatBarDisplayTitle = StatBarTitle_ImpactRadius;
    PowerStatBars[1].EvolvedBonuses[0] = Evolve_ImpactRadius;
    PowerStatBars[2].Data = ShieldBoost;
    PowerStatBars[2].Formula = EPowerStatBarFormula.EPowerStatBarFormula_Normal;
    PowerStatBars[2].srDisplayTotalToken = StatBarToken_RawValue;
    PowerStatBars[2].srStatBarDisplayTitle = $765460;
    PowerStatBars[2].EvolvedBonuses[1] = Evolve_ShieldBoost1;
    PowerStatBars[2].EvolvedBonuses[5] = Evolve_ShieldBoost2;
    PowerStatBars[3].Data = RestorePerSecond;
    PowerStatBars[3].Formula = EPowerStatBarFormula.EPowerStatBarFormula_Normal;
    PowerStatBars[3].srDisplayTotalToken = StatBarToken_RawValue;
    PowerStatBars[3].srStatBarDisplayTitle = $765770;
    PowerStatBars[3].EvolvedBonuses[1] = Evolve_ShieldBoost1;
    PowerStatBars[3].EvolvedBonuses[5] = Evolve_ShieldBoost2;
    PowerStatBars[4].Data = RestoreDuration;
    PowerStatBars[4].Formula = EPowerStatBarFormula.EPowerStatBarFormula_Normal;
    PowerStatBars[4].srDisplayTotalToken = StatBarToken_Time;
    PowerStatBars[4].srStatBarDisplayTitle = $766117;
    PowerStatBars[4].EvolvedBonuses[4] = Evolve_RestoreDurationBonus;
}
public function RecalculateAllPowerData(optional bool bReset = FALSE)
{
    Super(SFXPowerCustomActionBase).RecalculateAllPowerData(bReset);
    RecalculatePowerData(ShieldBoost, bReset);
    RecalculatePowerData(RestorePerSecond, bReset);
    RecalculatePowerData(RestoreDuration, bReset);
}
public function ReleaseBuffPower()
{
    OnPowerDetonated(m_oPawn.location, -Vector(m_oPawn.Rotation));
    ApplyTemporaryGameEffect(m_oPawn, Class'SFXGameEffect_DamageImmunity', HiddenImmunityDuration, 0.0, 'ShieldBoostImmunity', m_oPawn.Controller);
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    Begin Object Class=BioDynamicAnimSet Name=MY_DYN_HMM_BC_RifleTechToolActivate
        m_nmOrigSetName = 'HMM_BC_RifleTechToolActivate'
        Sequences = (AnimSequence'BIOG_HMM_BC_A.HMM_BC_RifleTechToolActivate_BC_Start', AnimSequence'BIOG_HMM_BC_A.HMM_BC_RifleTechToolActivate_BC_Start_Cover_Neutral', AnimSequence'BIOG_HMM_BC_A.HMM_BC_RifleTechToolActivate_BC_Start_Cover_Neutral_Mid', AnimSequence'BIOG_HMM_BC_A.HMM_BC_RifleTechToolActivate_BC_End', AnimSequence'BIOG_HMM_BC_A.HMM_BC_RifleTechToolActivate_BC_End_Cover_Neutral', AnimSequence'BIOG_HMM_BC_A.HMM_BC_RifleTechToolActivate_BC_End_Cover_Neutral_Mid')
        m_pBioAnimSetData = BioAnimSetData'BIOG_HMM_BC_A.HMM_BC_RifleTechToolActivate_BioAnimSetData'
    End Object
    ShieldBoost = {
                   DynamicBonuses = (), 
                   RankBonuses[0] = 0.0, 
                   RankBonuses[1] = 0.0, 
                   RankBonuses[2] = 0.300000012, 
                   RankBonuses[3] = 0.0, 
                   RankBonuses[4] = 0.0, 
                   RankBonuses[5] = 0.0, 
                   BaseValue = 400.0, 
                   CurrentValue = 0.0, 
                   Formula = EPowerDataFormula.Normal
                  }
    RestorePerSecond = {
                        DynamicBonuses = (), 
                        RankBonuses[0] = 0.0, 
                        RankBonuses[1] = 0.0, 
                        RankBonuses[2] = 0.300000012, 
                        RankBonuses[3] = 0.0, 
                        RankBonuses[4] = 0.0, 
                        RankBonuses[5] = 0.0, 
                        BaseValue = 100.0, 
                        CurrentValue = 0.0, 
                        Formula = EPowerDataFormula.Normal
                       }
    RestoreDuration = {
                       DynamicBonuses = (), 
                       RankBonuses[0] = 0.0, 
                       RankBonuses[1] = 0.0, 
                       RankBonuses[2] = 0.0, 
                       RankBonuses[3] = 0.0, 
                       RankBonuses[4] = 0.0, 
                       RankBonuses[5] = 0.0, 
                       BaseValue = 3.0, 
                       CurrentValue = 0.0, 
                       Formula = EPowerDataFormula.Normal
                      }
    Evolve_ImpactRadius = 0.400000006
    Evolve_ShieldBoost1 = 0.400000006
    Evolve_RechargeSpeed = 0.349999994
    Evolve_ShieldRegen = 0.200000003
    Evolve_ShieldRegenDuration = 12.0
    Evolve_ShieldBoost2 = 0.5
    Evolve_DamageReduction = 0.5
    Evolve_DamageReductionDuration = 6.0
    Evolve_MaxDamageReduction = 0.899999976
    Evolve_RestoreDurationBonus = 1.0
    HiddenImmunityDuration = 1.5
    CE_HealCrust = RvrClientEffect'BioVFX_MP4_Volus_Eng.VCFX.ShieldBoost_VolEng_VCFX'
    DetonationParameters = {ImpactFriends = TRUE, BlockedByObjects = FALSE}
    CustomCasterCrustParameters = {X = 1.5, Y = 0.0, Z = 0.0}
    CastAnimSet = MY_DYN_HMM_BC_RifleTechToolActivate
    fAnimPlayRate = 2.0
    CE_CasterCrustTemplate = RvrClientEffect'BioVFX_T_TechPowers._OmniTool.VCFX.OmniTool_Arm_Right_VCFX'
    CE_ReleaseEffectTemplate = RvrClientEffect'BioVFX_MP4_Volus_Eng.VCFX.ShieldBoost_Burst_VCFX'
    LeanOutToCast = FALSE
    bCustomCasterCrustParameters = TRUE
    Discipline = EBioCapMode.BIO_CAPMODE_TECH
    CooldownTime = {RankBonuses[1] = 0.25, BaseValue = 12.0, Formula = EPowerDataFormula.DivideByBonusSum}
    ImpactRadius = {BaseValue = 500.0}
    Ranks = ({
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $765461, 
              Evolved1Description = $765771, 
              Evolved2Name = $0, 
              Evolved2Description = $0
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $251098, 
              Evolved1Description = $619238, 
              Evolved2Name = $0, 
              Evolved2Description = $0
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $765463, 
              Evolved1Description = $765464, 
              Evolved2Name = $0, 
              Evolved2Description = $0
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $765465, 
              Evolved1Description = $765466, 
              Evolved2Name = $765467, 
              Evolved2Description = $765468
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $765469, 
              Evolved1Description = $765470, 
              Evolved2Name = $765471, 
              Evolved2Description = $765472
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $765679, 
              Evolved1Description = $765671, 
              Evolved2Name = $765680, 
              Evolved2Description = $765681
             }
            )
    PowerName = 'ShieldBoost'
    PowerCustomActionID = 38
    DisplayName = $765461
    Description = $765462
    Icon = 2
    IconResource = GFxMovieInfo'GUI_SF_ShldBoost.ShldBoost'
    TalentDescription = $765462
    PowerType = EPowerType.PowerType_Buff
    MinTimeBetweenActions = 0.5
}
