// Source: LE3, GethDest_Soldier_MP
// Initial decompilation: 9/7/2024 5:13:16 PM
// MILAN CHANGE - 12/21/2026 - Mgamerz
// Award the owner support points for shields given to other players
Class SFXPowerCustomActionMP_GethTurretHeal_MP5 extends SFXPowerCustomAction
    config(Game);

var Object.Vector BeamSourceLocation;
var Name BeamAttachBoneName;
var config float HealThreshold;
var RvrClientEffectInterface CE_HealCrust;
var instanced ParticleSystemComponent PSC_Beam;
var float BeamDuration;
var BioPawn BeamTarget;
var bool bBeamIsActive;

public function bool CanUsePower(Actor oTarget)
{
    local BioPawn oPawn;
    local SFXShield_Base Shields;
    local bool bTargetFound;
    
    foreach m_oPawn.WorldInfo.AllPawns(Class'BioPawn', oPawn, m_oPawn.location, MaximumRange.CurrentValue)
    {
        if (oPawn != m_oPawn && oPawn.IsFriendly(m_oPawn) && !oPawn.IsDead())
        {
            Shields = oPawn.GetShields();
            if (Shields != None && Shields.GetMaxShields() - Shields.GetCurrentShields() >= Damage.CurrentValue * HealThreshold)
            {
                bTargetFound = TRUE;
                break;
            }
        }
    }
    return bTargetFound && Super.CanUsePower(oTarget);
}
public function StartCustomAction()
{
    local BioPawn oPawn;
    local SFXShield_Base Shields;
    local BioPawn oBestTarget;
    local float fBestTargetRating;
    local float fDamage;
    
    if (m_oPawn.Role == ENetRole.ROLE_Authority)
    {
        foreach m_oPawn.WorldInfo.AllPawns(Class'BioPawn', oPawn, m_oPawn.location, MaximumRange.CurrentValue)
        {
            if (oPawn != m_oPawn && oPawn.IsFriendly(m_oPawn) && !oPawn.IsDead())
            {
                Shields = oPawn.GetShields();
                if (Shields != None)
                {
                    fDamage = Shields.GetMaxShields() - Shields.GetCurrentShields();
                    if (fDamage >= Damage.CurrentValue * HealThreshold)
                    {
                        if (oPawn == m_oPawn.Instigator)
                        {
                            oBestTarget = oPawn;
                            break;
                        }
                        else if (fDamage > fBestTargetRating)
                        {
                            fBestTargetRating = fDamage;
                            oBestTarget = oPawn;
                        }
                    }
                }
            }
        }
        m_oTargetToAimAt = oBestTarget;
        m_vLocationToAimAt = oBestTarget.location;
    }
    Super.StartCustomAction();
}
public event function TickCustomAction(float fDeltaTime)
{
    Super.TickCustomAction(fDeltaTime);
    if (bBeamIsActive)
    {
        UpdateBeam();
    }
}
public function OnOwnerDied()
{
    Super(SFXPowerCustomActionBase).OnOwnerDied();
    StopBeam();
}
public function ReleaseBuffPower()
{
    local RvrClientEffectInterface.RvrClientEffectTarget CETarget;
    local SFXShield_Base Shields;
    local BioPawn oBestTarget;
    // MILAN CHANGE - 12/21/2026 - Mgamerz
    local float OldShields;
    local SFXPawn_Player Caster;
    // END MILAN CHANGE
    
    oBestTarget = BioPawn(m_oTargetToAimAt);
    if (oBestTarget != None)
    {
        CETarget.SpawnValue.X = 1.0;
        CETarget.Instigator = oBestTarget;
        Class'RvrClientEffectManager'.static.GetClientEffectManager().PlayOnTarget(CE_HealCrust, CETarget);
        Shields = oBestTarget.GetShields();
        if (Shields != None)
        {
            // MILAN CHANGE - 12/21/2026 - Mgamerz
            // Award the turret's owner support points
            OldShields = Shields.GetCurrentShields();
            Shields.SetCurrentShields(FMin(Shields.GetCurrentShields() + Damage.CurrentValue, Shields.GetMaxShields()));
            Caster = SFXPawn_Player(m_oPawn.Instigator);
            if (Caster != None && SFXPRIMP(Caster.PlayerReplicationInfo) != None && !oBestTarget.IsInState('Downed', ))
            {
                SFXPRIMP(Caster.PlayerReplicationInfo).AwardSupportShields(Caster, oBestTarget, OldShields, Shields.GetCurrentShields(), Shields.GetMaxShields());
            }
            // END MILAN CHANGE
        }
        BeamTarget = oBestTarget;
        if (BeamTarget.Mesh != None)
        {
            BeamTarget.Mesh.AttachComponent(PSC_Beam, BeamAttachBoneName);
            PSC_Beam.SetDepthPriorityGroup(BeamTarget.Mesh.DepthPriorityGroup);
            PSC_Beam.SetTickGroup(3);
            bBeamIsActive = TRUE;
            PSC_Beam.ActivateSystem();
            PSC_Beam.SetHidden(FALSE);
            UpdateBeam();
            BeamSourceLocation = m_oPawn.Mesh.GetBoneLocation('Root');
            m_oPawn.SetTimer(BeamDuration, FALSE, 'StopBeam', Self);
        }
    }
}
public final function StopBeam()
{
    bBeamIsActive = FALSE;
    PSC_Beam.SetActive(FALSE);
    PSC_Beam.SetHidden(TRUE);
    if (BeamTarget != None)
    {
        BeamTarget.Mesh.DetachComponent(PSC_Beam);
    }
    BeamTarget = None;
}
public final function UpdateBeam()
{
    if (PSC_Beam != None && BeamTarget != None)
    {
        PSC_Beam.SetVectorParameter('Impact', BeamSourceLocation);
    }
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    Begin Object Class=ParticleSystemComponent Name=BeamPSC0
        Template = ParticleSystem'BioVFX_DLC_MP1_Geth.Particles.ShieldGen_Gth_Beam'
        bAutoActivate = FALSE
        ReplacementPrimitive = None
    End Object
    BeamAttachBoneName = 'Chest'
    HealThreshold = 0.5
    CE_HealCrust = RvrClientEffect'BioVFX_DLC_MP1_Geth.VCFX.ShieldBoost_GthTurret_VCFX'
    PSC_Beam = BeamPSC0
    BeamDuration = 1.0
    Discipline = EBioCapMode.BIO_CAPMODE_TECH
    PowerName = 'GethTurretHeal'
    PowerCustomActionID = 57
    Rank = 1.0
    DelayBeforeFirstUse = 1.0
    UsesSharedCooldown = FALSE
    PowerType = EPowerType.PowerType_Buff
}
