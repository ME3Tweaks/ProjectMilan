// Source: LE3, N7_Engineer_MP
// Initial decompilation: 9/7/2024 4:01:42 PM
// MILAN CHANGE - 12/21/2026 - Mgamerz
// Award the owner support points for shields given to other players
Class SFXPowerCustomActionMP_SupplyTurret extends SFXPowerCustomAction
    config(Game);

var config SFXPowerCustomActionBase.PowerData TimeBetweenAmmoResupply;
var config SFXPowerCustomActionBase.PowerData TimeBetweenGrenadeResupply;
var config SFXPowerCustomActionBase.PowerData BonusShieldsGranted;
var config SFXPowerCustomActionBase.PowerData BuffRadius;
var config SFXPreAsyncWorkTicker.AreaEffectParameters ExplosionParameters;
var transient Object.Vector CachedSupplyZoneLocation;
var Object.Vector PylonOffset;
var Name Evolve3Category;
var Name Evolve4Category;
var Name ShieldCategory;
var config float Evolve_AmmoSupplyFrequencyBonus;
var config float Evolve_GrenadeSupplyFrequencyBonus;
var config float Evolve_BuffRadiusBonus;
var config float Evolve_WeaponDamageBonus;
var config float Evolve_PowerDamageBonus;
var config float Evolve_MaxShieldsBonus;
var config int Evolve_NumExtraGrenades;
var config float AmmoGrenadeDuration;
var stringref NotRecommended_PylonDeployed;
var clearcrosslevel SFXSupplyZone SupplyZone;
var config float BuffDuration;

public function StartCustomAction()
{
    if (m_oPC == None)
    {
        m_oPC = SFXPlayerController(m_oPawn.Controller);
    }
    Super.StartCustomAction();
}
public function ApplyBonus(Name Parameter, SFXGameEffect Bonus, optional bool bRemove = FALSE)
{
    Super.ApplyBonus(Parameter, Bonus, bRemove);
}
public function ClientDoPowerSubsequentImpact(Actor oActor, optional int CustomActionReactionType, optional float Duration, optional int ImpactCount, optional float Delay, optional bool DoCallback)
{
    switch (ImpactCount)
    {
        case -1:
            ApplyBuffs(SFXPawn_Player(oActor));
            break;
        default:
            DoAreaExplosionForActor(oActor, CachedSupplyZoneLocation, ImpactCount, Damage.CurrentValue, Class'SFXDamageType_SupplyPylon', Force.CurrentValue, ExplosionParameters, 0, None);
            if (BioPawn(oActor) != None)
            {
                BioPawn(oActor).ClientPlayAnimatedReaction(CustomActionReactionType);
            }
            break;
    }
}
public function EvolvePower(SFXPowerCustomActionBase.EEvolveChoice choice)
{
    Super(SFXPowerCustomActionBase).EvolvePower(choice);
    switch (choice)
    {
        case EEvolveChoice.EvolveChoice1:
            AddEvolvedRankBonus(TimeBetweenAmmoResupply, Evolve_AmmoSupplyFrequencyBonus);
            AddEvolvedRankBonus(TimeBetweenGrenadeResupply, Evolve_GrenadeSupplyFrequencyBonus);
            break;
        case EEvolveChoice.EvolveChoice2:
            AddEvolvedRankBonus(BuffRadius, Evolve_BuffRadiusBonus);
            break;
        case EEvolveChoice.EvolveChoice3:
            break;
        case EEvolveChoice.EvolveChoice4:
            AddEvolvedRankBonus(Damage, Evolve_PowerDamageBonus);
            break;
        case EEvolveChoice.EvolveChoice5:
            break;
        case EEvolveChoice.EvolveChoice6:
            AddEvolvedRankBonus(BonusShieldsGranted, Evolve_MaxShieldsBonus);
            break;
        default:
    }
    RecalculateAllPowerInfo();
}
public function OnOwnerDestroyed()
{
    Super(SFXPowerCustomActionBase).OnOwnerDestroyed();
    if (m_oPawn != None && m_oPawn.Role == ENetRole.ROLE_Authority && SupplyZone != None)
    {
        SupplyZone.Destroy();
    }
}
public function PopulatePowerStatBarEvolves()
{
    PowerStatBars.Length = 5;
    PowerStatBars[0].Data = CooldownTime;
    PowerStatBars[0].srDisplayTotalToken = StatBarToken_Time;
    PowerStatBars[0].srStatBarDisplayTitle = StatBarTitle_Cooldown;
    PowerStatBars[1].Data = TimeBetweenAmmoResupply;
    PowerStatBars[1].srDisplayTotalToken = StatBarToken_Time;
    PowerStatBars[1].srStatBarDisplayTitle = $746478;
    PowerStatBars[1].EvolvedBonuses[0] = Evolve_AmmoSupplyFrequencyBonus;
    PowerStatBars[2].Data = TimeBetweenGrenadeResupply;
    PowerStatBars[2].srDisplayTotalToken = StatBarToken_Time;
    PowerStatBars[2].srStatBarDisplayTitle = $746479;
    PowerStatBars[2].EvolvedBonuses[0] = Evolve_GrenadeSupplyFrequencyBonus;
    PowerStatBars[3].Data = BonusShieldsGranted;
    PowerStatBars[3].Formula = EPowerStatBarFormula.EPowerStatBarFormula_Percent;
    PowerStatBars[3].srDisplayTotalToken = StatBarToken_Percent;
    PowerStatBars[3].srStatBarDisplayTitle = $746480;
    PowerStatBars[3].EvolvedBonuses[5] = Evolve_MaxShieldsBonus;
    PowerStatBars[4].Data = BuffRadius;
    PowerStatBars[4].Formula = EPowerStatBarFormula.EPowerStatBarFormula_Distance;
    PowerStatBars[4].srDisplayTotalToken = StatBarToken_Distance;
    PowerStatBars[4].srStatBarDisplayTitle = StatBarTitle_ImpactRadius;
    PowerStatBars[4].EvolvedBonuses[1] = Evolve_BuffRadiusBonus;
}
public function RecalculateAllPowerData(optional bool bReset = FALSE)
{
    Super(SFXPowerCustomActionBase).RecalculateAllPowerData(bReset);
    RecalculatePowerData(TimeBetweenAmmoResupply, bReset);
    RecalculatePowerData(TimeBetweenGrenadeResupply, bReset);
    RecalculatePowerData(BonusShieldsGranted, bReset);
    RecalculatePowerData(BuffRadius, bReset);
}
public function StartCastAnimations()
{
    local Object.Vector X;
    local Object.Vector Y;
    local Object.Vector Z;
    local Object.Vector SpawnLocation;
    
    DestroySupplyZone();
    Super.StartCastAnimations();
    if (m_oPawn.Role == ENetRole.ROLE_Authority)
    {
        GetAxes(m_oPawn.Rotation, X, Y, Z);
        SpawnLocation = m_oPawn.location;
        SpawnLocation.Z -= m_oPawn.CylinderComponent.CollisionHeight;
        SpawnLocation += X * PylonOffset.X + Y * PylonOffset.Y + Z * PylonOffset.Z;
        SupplyZone = m_oPawn.Spawn(Class'SFXSupplyZone', m_oPawn, 'SupplyZone', SpawnLocation, , , TRUE, FALSE);
        SupplyZone.Instigator = m_oPawn;
    }
}
public function ApplyBuffs(SFXPawn_Player Target)
{
    local SFXPowerManager PowerManager;
    local SFXModule_GameEffectManager GEManager;
    local SFXGameEffect ShieldBonus;
    local SFXGameEffect WeaponBonus;
    local SFXGameEffect PowerBonus;
    local bool bNewBuff;
    // MILAN CHANGE - 12/21/2026 - Mgamerz
    local SFXShield_Base Shields;
    local float OldShields;
    local float OldMaxShields;
    // END MILAN CHANGE
    
    PowerManager = Target.PowerManager;
    if (PowerManager != None)
    {
        GEManager = Target.GetModule(Class'SFXModule_GameEffectManager');
        if (GEManager != None)
        {
            ShieldBonus = GEManager.GetFirstEffectOfTypeAndCategory(Class'SFXGameEffect_ShieldPercentBonus_MP3', ShieldCategory);
            if (ShieldBonus != None)
            {
                ShieldBonus.CurrentTime = 0.0;
            }
            else
            {
                // MILAN CHANGE - 12/21/2026 - Mgamerz
                // Award support points for shields granted, only when the buff is new
                Shields = Target.GetShields();
                if (Shields != None)
                {
                    OldShields = Shields.GetCurrentShields();
                    OldMaxShields = Shields.GetMaxShields();
                }
                GEManager.CreateAndApplyEffect(Class'SFXGameEffect_ShieldPercentBonus_MP3', ShieldCategory, BuffDuration, 1, BonusShieldsGranted.CurrentValue);
                if (Shields != None && SFXPRIMP(m_oPawn.PlayerReplicationInfo) != None && !Target.IsInState('Downed', ))
                {
                    SFXPRIMP(m_oPawn.PlayerReplicationInfo).AwardSupportShields(SFXPawn_Player(m_oPawn), Target, OldShields, Shields.GetCurrentShields(), OldMaxShields);
                }
                // END MILAN CHANGE
                bNewBuff = TRUE;
            }
            if (IsEvolvedWithChoice(2))
            {
                WeaponBonus = GEManager.GetFirstEffectOfTypeAndCategory(Class'SFXGameEffect_WeaponDamageBonus', Evolve3Category);
                if (WeaponBonus != None)
                {
                    WeaponBonus.CurrentTime = 0.0;
                }
                else
                {
                    GEManager.CreateAndApplyEffect(Class'SFXGameEffect_WeaponDamageBonus', Evolve3Category, BuffDuration, 1, Evolve_WeaponDamageBonus);
                    bNewBuff = TRUE;
                }
            }
            if (IsEvolvedWithChoice(3))
            {
                PowerBonus = GEManager.GetFirstEffectOfTypeAndCategory(Class'SFXGameEffect_PowerBonus', Evolve4Category);
                if (PowerBonus != None)
                {
                    PowerBonus.CurrentTime = 0.0;
                }
                else
                {
                    GEManager.CreateAndApplyEffect(Class'SFXGameEffect_PowerBonus', Evolve4Category, BuffDuration, 1, Evolve_PowerDamageBonus);
                    bNewBuff = TRUE;
                }
            }
            if (bNewBuff && SupplyZone != None)
            {
                SupplyZone.PlayBeamEffect(Target);
                if (ShouldReplicate())
                {
                    ReplicatePowerSubsequentImpact(Target, , , -1);
                }
            }
        }
    }
}
public function DestroySupplyZone()
{
    if (m_oPawn == None || m_oPawn.Role < ENetRole.ROLE_Authority)
    {
        return;
    }
    if (SupplyZone != None)
    {
        SupplyZone.QueueExplosion();
        SupplyZone = None;
    }
    m_oPawn.ClearTimer('UpdatePylon', Self);
}
public function SupplyZoneExplosion(SFXSupplyZone ExplodingSupplyZone)
{
    AreaExplosion(ExplodingSupplyZone.location, ImpactRadius.CurrentValue, Damage.CurrentValue, Class'SFXDamageType_SupplyPylon', Force.CurrentValue, ExplosionParameters, 0);
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    Begin Object Class=BioDynamicAnimSet Name=MY_DYN_HMM_CB_Engineer_CON_MP3
        m_nmOrigSetName = 'HMM_CB_Engineer_CON_MP3'
        Sequences = (AnimSequence'BIOG_HMM_CB_CON_MP3.HMM_CB_Engineer_CON_MP3_BC_Start', AnimSequence'BIOG_HMM_CB_CON_MP3.HMM_CB_Engineer_CON_MP3_CB_Engineer_SupplyPilon')
        m_pBioAnimSetData = BioAnimSetData'BIOG_HMM_CB_CON_MP3.HMM_CB_Engineer_CON_MP3_BioAnimSetData'
    End Object
    TimeBetweenAmmoResupply = {
                               DynamicBonuses = (), 
                               RankBonuses[0] = 0.0, 
                               RankBonuses[1] = 0.0, 
                               RankBonuses[2] = 0.150000006, 
                               RankBonuses[3] = 0.0, 
                               RankBonuses[4] = 0.0, 
                               RankBonuses[5] = 0.0, 
                               BaseValue = 15.0, 
                               CurrentValue = 0.0, 
                               Formula = EPowerDataFormula.DivideByBonusSum
                              }
    TimeBetweenGrenadeResupply = {
                                  DynamicBonuses = (), 
                                  RankBonuses[0] = 0.0, 
                                  RankBonuses[1] = 0.0, 
                                  RankBonuses[2] = 0.150000006, 
                                  RankBonuses[3] = 0.0, 
                                  RankBonuses[4] = 0.0, 
                                  RankBonuses[5] = 0.0, 
                                  BaseValue = 20.0, 
                                  CurrentValue = 0.0, 
                                  Formula = EPowerDataFormula.DivideByBonusSum
                                 }
    BonusShieldsGranted = {
                           DynamicBonuses = (), 
                           RankBonuses[0] = 0.0, 
                           RankBonuses[1] = 0.0, 
                           RankBonuses[2] = 0.0, 
                           RankBonuses[3] = 0.0, 
                           RankBonuses[4] = 0.0, 
                           RankBonuses[5] = 0.0, 
                           BaseValue = 0.25, 
                           CurrentValue = 0.0, 
                           Formula = EPowerDataFormula.BonusIsHardValue
                          }
    BuffRadius = {
                  DynamicBonuses = (), 
                  RankBonuses[0] = 0.0, 
                  RankBonuses[1] = 0.0, 
                  RankBonuses[2] = 0.0, 
                  RankBonuses[3] = 0.0, 
                  RankBonuses[4] = 0.0, 
                  RankBonuses[5] = 0.0, 
                  BaseValue = 400.0, 
                  CurrentValue = 0.0, 
                  Formula = EPowerDataFormula.Normal
                 }
    ExplosionParameters = {
                           ConeDirection = {X = 0.0, Y = 0.0, Z = 0.0}, 
                           HitDirectionOffset = {Pitch = 0, Yaw = 0, Roll = 0}, 
                           ConeAngle = 0.0, 
                           ImpactFriends = FALSE, 
                           ImpactDeadPawns = FALSE, 
                           ImpactPlaceables = TRUE, 
                           BlockedByObjects = TRUE, 
                           DistancedSorted = FALSE
                          }
    PylonOffset = {X = 15.0, Y = 23.0, Z = 0.0}
    Evolve3Category = 'WeaponDamageCategory'
    Evolve4Category = 'PowerDamageCategory'
    ShieldCategory = 'MaxShieldsCategory'
    Evolve_AmmoSupplyFrequencyBonus = 0.25
    Evolve_GrenadeSupplyFrequencyBonus = 0.25
    Evolve_BuffRadiusBonus = 0.400000006
    Evolve_WeaponDamageBonus = 0.150000006
    Evolve_PowerDamageBonus = 0.150000006
    Evolve_MaxShieldsBonus = 0.25
    Evolve_NumExtraGrenades = 1
    AmmoGrenadeDuration = 15.0
    NotRecommended_PylonDeployed = $745451
    BuffDuration = 5.0
    BS_EndCastAnimation = {
                           AnimName = ('CB_Engineer_SupplyPilon', 
                                       'None', 
                                       'None', 
                                       'None', 
                                       'None', 
                                       'None', 
                                       'None', 
                                       'None', 
                                       'None', 
                                       'None', 
                                       'None', 
                                       'None'
                                      )
                          }
    CustomCasterCrustParameters = {X = 1.0, Y = 0.0, Z = 0.0}
    CastAnimSet = MY_DYN_HMM_CB_Engineer_CON_MP3
    fEndAnimBlendOutTime = 0.400000006
    CE_CasterCrustTemplate = RvrClientEffectMulti'BioVFX_T_TechPowers._OmniTool.VCFX.OmniTool_RightFull_VCFX_M'
    CastSound = WwiseEvent'Wwise_Power_DLC_STurret.Play_power_DLC_P_sturret_cast'
    HenchmanCastSound = WwiseEvent'Wwise_Power_DLC_STurret.Play_power_DLC_NP_sturret_cast'
    bCustomImpactLogic = TRUE
    bPlayStartCastAnim = FALSE
    bCustomCasterCrustParameters = TRUE
    Discipline = EBioCapMode.BIO_CAPMODE_TECH
    ERootMotionMode = ERootMotionMode.RMM_Accel
    CooldownTime = {RankBonuses[1] = 0.25, BaseValue = 30.0, Formula = EPowerDataFormula.DivideByBonusSum}
    MaximumRange = {BaseValue = 6000.0}
    ImpactRadius = {BaseValue = 600.0}
    Damage = {BaseValue = 700.0}
    Force = {BaseValue = 500.0}
    Ranks = ({
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $745420, 
              Evolved1Description = $746477, 
              Evolved2Name = $0, 
              Evolved2Description = $0
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $745422, 
              Evolved1Description = $745423, 
              Evolved2Name = $0, 
              Evolved2Description = $0
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $745424, 
              Evolved1Description = $745425, 
              Evolved2Name = $0, 
              Evolved2Description = $0
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $745426, 
              Evolved1Description = $745427, 
              Evolved2Name = $745428, 
              Evolved2Description = $745429
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $745430, 
              Evolved1Description = $745431, 
              Evolved2Name = $745432, 
              Evolved2Description = $745433
             }, 
             {
              Icon = 2, 
              Name = $0, 
              Description = $0, 
              Evolved1Name = $745434, 
              Evolved1Description = $745435, 
              Evolved2Name = $745436, 
              Evolved2Description = $745437
             }
            )
    PowerName = 'SupplyTurret'
    PowerCustomActionID = 32
    DisplayName = $745420
    Description = $745421
    Icon = 2
    IconResource = GFxMovieInfo'GUI_SF_SupplyPyln.SupplyPyln'
    TalentDescription = $745421
    PowerType = EPowerType.PowerType_Buff
    bLockPawnRotation = TRUE
    bDisableMovement = TRUE
    bHideWeapon = TRUE
    bBlockingAction = TRUE
}
