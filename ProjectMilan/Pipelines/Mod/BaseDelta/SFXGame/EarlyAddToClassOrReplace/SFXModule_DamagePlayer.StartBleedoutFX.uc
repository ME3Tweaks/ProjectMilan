// MILAN CHANGE - 12/15/2026 - Mgamerz
// Bleedout screen and sound, moved out of StartBleedOut
// Also run when a shield break skips the shield gate
public final simulated function StartBleedoutFX()
{
    local bool bIsAutoBot;
    local BioWorldInfo WorldInfo;
    local PlayerController PC;
    local bool bFXRunning;

    WorldInfo = BioWorldInfo(ModuleOwner.WorldInfo);
    if (WorldInfo != None && WorldInfo.GetAutoBotsEnabled())
    {
        foreach WorldInfo.AllControllers(Class'PlayerController', PC)
        {
            if (PC != None && PC.IsLocalPlayerController() && PC.GetViewTarget() == ModuleOwner)
            {
                bIsAutoBot = TRUE;
                break;
            }
        }
    }
    if (!Pawn(ModuleOwner).IsLocallyControlled() && !bIsAutoBot)
    {
        return;
    }
    bFXRunning = ModuleOwner.IsTimerActive('UpdateBleedoutFX', Self);
    ModuleOwner.SetTimer(ShieldPresentationTime, FALSE, 'WaitForShieldPresentation', Self);
    ModuleOwner.SetTimer(0.0500000007, TRUE, 'UpdateBleedoutFX', Self);
    if (WwiseComponent == None)
    {
        WwiseComponent = Class'WwiseAudioComponent'.static.CreateComponentFromScript(ModuleOwner, "_BleedOut");
        if (WwiseComponent != None)
        {
            WwiseComponent.SetGlobalRTPCFromScript(BleedOutRTPC, 0.0);
        }
    }
    if (WwiseComponent != None)
    {
        if (bFXRunning)
        {
            WwiseComponent.@Stop(BleedOutEventPair);
        }
        WwiseComponent.Play(BleedOutEventPair);
    }
    if (CE_BleedOut != None && !bFXRunning)
    {
        CE_Bleedout_GUID = Class'RvrClientEffectManager'.static.GetClientEffectManager().Start(CE_BleedOut, ModuleOwner);
        if (MIC_Bleedout != None)
        {
            CurrentBleedoutVFXParam = 0.0;
            MIC_Bleedout.SetScalarParameterValue('fb_Damage', CurrentBleedoutVFXParam);
        }
    }
}
