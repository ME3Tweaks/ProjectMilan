// MILAN CHANGE - 12/14/2026 - Mgamerz
// Clients only saw the host toggle the particle box; now driven by replicated bAmmoMeshVisible
// MILAN CHANGE - 12/18/2026 - Mgamerz
// Don't consume when they don't give anything
Class SFXAmmoContainer_Simulator extends SFXAmmoContainer
    placeable;

var instanced ParticleSystemComponent PSC_AmmoBox;
var float AmmoPctMultiplier;
var bool bSkullDisableOn;

public event simulated function ReplicatedEvent(Name VarName)
{
    Super.ReplicatedEvent(VarName);
    if (VarName == 'bAmmoMeshVisible')
    {
        UpdateAmmoBoxVisibility();
    }
}
public final simulated function UpdateAmmoBoxVisibility()
{
    if (bAmmoMeshVisible)
    {
        PSC_AmmoBox.ActivateSystem(TRUE);
    }
    else
    {
        PSC_AmmoBox.DeactivateSystem();
    }
}
public simulated function SetInitialState()
{
    Super.SetInitialState();
    UpdateAmmoBoxVisibility();
}
public function GiveAmmo(Pawn TargetPawn)
{
    local SFXGRI GRI;
    local float AmmoAwardPct;
    local SFXWeapon Weapon;
    local SFXPawn_Player pPawn;
    local int idx;
    local SFXInventoryManager InvManager;

    pPawn = SFXPawn_Player(TargetPawn);
    if (pPawn == None || pPawn.InvManager == None || WorldInfo == None)
    {
        return;
    }
    GRI = SFXGRI(WorldInfo.GRI);
    if (GRI == None || GRI.DifficultyHandler == None)
    {
        return;
    }
    AmmoAwardPct = GRI.DifficultyHandler.AmmoPct * AmmoPctMultiplier;
    foreach TargetPawn.InvManager.InventoryActors(Class'SFXWeapon', Weapon)
    {
        if (SFXHeavyWeapon(Weapon) == None)
        {
            Weapon.AddAmmo(int(float(Weapon.GetMaxSpareAmmo()) * AmmoAwardPct));
        }
    }
    if (GRI.bMultiplayer)
    {
        InvManager = SFXInventoryManager(pPawn.InvManager);
        if (InvManager != None && InvManager.bCanPickUpGrenades)
        {
            InvManager.AdjustResource(3, GRI.DifficultyHandler.GrenadesPerDrop, TRUE, FALSE);
        }
    }
    else if (pPawn.Squad != None)
    {
        for (idx = 0; idx < pPawn.Squad.Members.Length; idx++)
        {
            if (pPawn.Squad.Members[idx] != None && pPawn.Squad.Members[idx].InvManager != None)
            {
                InvManager = SFXInventoryManager(pPawn.Squad.Members[idx].InvManager);
                if (InvManager != None && InvManager.bCanPickUpGrenades)
                {
                    InvManager.AdjustResource(3, GRI.DifficultyHandler.GrenadesPerDrop, TRUE, FALSE);
                }
            }
        }
    }
}
public final simulated function bool CanPickUpSimulatorGrenades(Pawn ChkPawn)
{
    local SFXGRI GRI;
    local SFXInventoryManager InvManager;
    local BioBaseSquad Squad;
    local int idx;

    if (ChkPawn == None || ChkPawn.InvManager == None)
    {
        return FALSE;
    }
    GRI = SFXGRI(WorldInfo.GRI);
    if (GRI != None && GRI.bMultiplayer)
    {
        InvManager = SFXInventoryManager(ChkPawn.InvManager);
        return InvManager != None && InvManager.bCanPickUpGrenades && InvManager.GetResource(3) < InvManager.GetMaxGrenades();
    }
    if (BioPawn(ChkPawn) != None && BioPawn(ChkPawn).Squad != None)
    {
        Squad = BioPawn(ChkPawn).Squad;
        for (idx = 0; idx < Squad.Members.Length; idx++)
        {
            if (Squad.Members[idx] != None && Squad.Members[idx].InvManager != None)
            {
                InvManager = SFXInventoryManager(Squad.Members[idx].InvManager);
                if (InvManager != None && InvManager.bCanPickUpGrenades && InvManager.GetResource(3) < InvManager.GetMaxGrenades())
                {
                    return TRUE;
                }
            }
        }
    }
    return FALSE;
}
public simulated function ShowAmmoFullMessage(Pawn Other)
{
    if (!bSkullDisableOn)
    {
        Super(SFXDroppedAmmo).ShowAmmoFullMessage(Other);
    }
}
public function DisableFromSkull()
{
    bSkullDisableOn = TRUE;
    SetTickIsDisabled(TRUE);
    PSC_AmmoBox.DeactivateSystem();
}
public function EnableFromSkull()
{
    bSkullDisableOn = FALSE;
    SetTickIsDisabled(FALSE);
    PSC_AmmoBox.ActivateSystem(TRUE);
}

state Sleeping 
{
    public event function EndState(Name NextStateName)
    {
        PSC_AmmoBox.ActivateSystem(TRUE);
    }
    public event function BeginState(Name PreviousStateName)
    {
        PSC_AmmoBox.DeactivateSystem();
    }
    
    stop;
};
auto state Pickup 
{
    public simulated function bool ValidTouch(Pawn Other)
    {
        if (bTickIsDisabled)
        {
            return FALSE;
        }
        if (Other == None || !Other.bCanPickupInventory || Other.DrivenVehicle == None && Other.Controller == None)
        {
            return FALSE;
        }
        return CanPickUpAmmo(Other) || CanPickUpSimulatorGrenades(Other);
    }
    
    stop;
};

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    Begin Template Class=CylinderComponent Name=CollisionCylinder
        ReplacementPrimitive = None
    End Template
    Begin Template Class=DynamicLightEnvironmentComponent Name=MyLightEnvironment
    End Template
    Begin Object Class=ParticleSystemComponent Name=AmmoBoxPSCO
        Template = ParticleSystem'BioVFX_Exp3_CitSim.Particles.Ammo_Pickup'
        bAutoActivate = FALSE
        ReplacementPrimitive = None
    End Object
    Begin Template Class=StaticMeshComponent Name=DroppedAmmoMesh0
        StaticMesh = StaticMesh'BioDpl_CombatPlaceable.Generic.Temp_Generic'
        Materials = (None)
        ReplacementPrimitive = None
        LightEnvironment = None
        HiddenGame = TRUE
        CastShadow = FALSE
        bCastDynamicShadow = FALSE
    End Template
    PSC_AmmoBox = AmmoBoxPSCO
    AmmoPctMultiplier = 2.0
    bRespawns = TRUE
    AmmoMesh = DroppedAmmoMesh0
    LightEnvironment = MyLightEnvironment
    Components = (None, CollisionCylinder, MyLightEnvironment, DroppedAmmoMesh0, AmmoBoxPSCO)
    CollisionComponent = DroppedAmmoMesh0
    // RespawnTime is 7 cause it gives grenades and 2x ammo
    RespawnTime = 7.0
}