// MILAN CHANGE - 11/29/2026 - Mgamerz
// Collector Sniper Rifle Reticle changes colors as it heats up to tell the player they're about to hit the cooldown
// Might need to make some stronger indicators in a future update
Class SFXGUI_CollectorSniperZoomReticle extends SFXGUI_CerberusSniperZoomReticle within SFXSFHandler_Reticle
    config(UI);

// Variables
var transient GFxValue m_oCrosshair;
var transient GFxValue m_oCrossGlow;
var transient float m_fLastHeat;
var transient float m_fRefreshTime;
var float m_fLayerRefreshDuration;
var float m_fFullHeatAmmoFraction;

// Functions
public event function PerformReticleShow(bool bInstant)
{
    Super.PerformReticleShow(bInstant);
    ResetHeatLayers();
}
public event function PerformReticleHide(bool bInstant)
{
    Super.PerformReticleHide(bInstant);
    ResetHeatLayers();
}
public event function Update(float fDeltaT)
{
    local float fHeat;

    Super.Update(fDeltaT);
    if (m_fRefreshTime > 0.0)
    {
        m_fRefreshTime -= fDeltaT;
        m_oCrosshair = None;
        m_oCrossGlow = None;
        m_fLastHeat = -1.0;
    }
    if (m_oCrosshair == None || m_oCrossGlow == None)
    {
        if (!ResolveHeatLayers())
        {
            return;
        }
    }
    fHeat = GetHeat();
    if (Abs(fHeat - m_fLastHeat) > 0.00499999989)
    {
        ApplyHeat(fHeat);
    }
}
public final function ResetHeatLayers()
{
    m_oCrosshair = None;
    m_oCrossGlow = None;
    m_fLastHeat = -1.0;
    m_fRefreshTime = m_fLayerRefreshDuration;
}
public final function bool ResolveHeatLayers()
{
    local GFxValue oScope;

    if (m_oActualReticle == None)
    {
        return FALSE;
    }
    oScope = m_oActualReticle.GetObject("scope");
    if (oScope == None)
    {
        return FALSE;
    }
    m_oCrosshair = oScope.GetObject("crosshair");
    m_oCrossGlow = oScope.GetObject("crossglow");
    m_fLastHeat = -1.0;
    return m_oCrosshair != None && m_oCrossGlow != None;
}
public final function float GetHeat()
{
    local int nMagSize;

    if (m_oWeapon == None)
    {
        return 0.0;
    }
    nMagSize = m_oWeapon.GetMagazineSize();
    if (nMagSize <= 0)
    {
        return 0.0;
    }
    return FClamp((1.0 - float(m_oWeapon.GetAmmoCountInMagazine()) / float(nMagSize)) / (1.0 - m_fFullHeatAmmoFraction), 0.0, 1.0);
}

// Heat map is Green -> yellow -> orange -> red
// Reticle turns fully red just before you run out of ammo, rather than right as you do
public final function ApplyHeat(float fHeat)
{
    local ASColorTransform Tint;
    local float fT;

    m_fLastHeat = fHeat;
    if (fHeat < 0.400000006)
    {
        fT = fHeat / 0.400000006;
        Tint.Multiply.R = Lerp(0.482352972, 1.0, fT);
        Tint.Multiply.G = Lerp(0.968627453, 0.901960790, fT);
        Tint.Multiply.B = Lerp(0.352941185, 0.235294119, fT);
    }
    else if (fHeat < 0.699999988)
    {
        fT = (fHeat - 0.400000006) / 0.300000012;
        Tint.Multiply.R = 1.0;
        Tint.Multiply.G = Lerp(0.901960790, 0.549019635, fT);
        Tint.Multiply.B = Lerp(0.235294119, 0.117647059, fT);
    }
    else
    {
        fT = (fHeat - 0.699999988) / 0.300000012;
        Tint.Multiply.R = 1.0;
        Tint.Multiply.G = Lerp(0.549019635, 0.156862751, fT);
        Tint.Multiply.B = 0.117647059;
    }
    Tint.Multiply.A = 1.0;
    m_oCrosshair.SetColorTransform(Tint);
    Tint.Multiply.A = FMin(1.5, (fHeat ** 1.29999995) * 1.5);
    m_oCrossGlow.SetColorTransform(Tint);
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    m_fLastHeat = -1.0
    m_fLayerRefreshDuration = 0.600000024
    m_fFullHeatAmmoFraction = 0.100000001
    m_oMovieResource = GFxMovieInfo'GUI_SF_WpnReticleColSnp_Milan.WpnReticleColSnp' // MILAN CHANGE - Heat-tinted crosshair movie
    m_bScriptUpdate = TRUE
}
