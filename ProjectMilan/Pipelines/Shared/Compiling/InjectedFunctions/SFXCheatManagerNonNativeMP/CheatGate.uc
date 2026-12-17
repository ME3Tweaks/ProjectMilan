// NEW to Milan - 11/28/2026 - Mgamerz
// Gameplay cheats only work in private and friends games
public final function bool CanUseCheat(Name CheatName)
{
    if (SFXPlayerControllerMP(Outer) != None && SFXPlayerControllerMP(Outer).IsCheatAllowed())
    {
        return TRUE;
    }
    Outer.ClientMessage(CheatName @ "only works in private and friends games");
    return FALSE;
}
public exec function God()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).God();
}
public exec function Min1Health(bool B)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).Min1Health(B);
}
public exec function PartyMin1Health(bool B)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).PartyMin1Health(B);
}
public exec function EnableDamage(bool B)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).EnableDamage(B);
}
public exec function Damage(string Target, float Amount)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).Damage(Target, Amount);
}
public exec function KillTarget()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).KillTarget();
}
public exec function KillEnemies()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).KillEnemies();
}
public exec function KillParty()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).KillParty();
}
public exec function KillAll(Class<Actor> aClass)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(CheatManager).KillAll(aClass);
}
public exec function KillPawns()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(CheatManager).KillPawns();
}
public exec function KillViewedActor()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(CheatManager).KillViewedActor();
}
public exec function Revive()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).Revive();
}
public exec function RevivePawn(string PawnName)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).RevivePawn(PawnName);
}
public exec function Respawn()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).Respawn();
}
public exec function GiveSuperGun()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).GiveSuperGun();
}
public exec function BotsSuperGun()
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super.BotsSuperGun();
}
public exec function EnablePowerCooldown(bool bEnable)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).EnablePowerCooldown(bEnable);
}
public exec function GiveItem(string sTarget, Name nmItemLabel)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).GiveItem(sTarget, nmItemLabel);
}
public exec function Slomo(float T)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    Super(BioCheatManager).Slomo(T);
}
// MILAN CHANGE - 12/14/2026 - Mgamerz
// Run only on host
public exec function ChangeSize(float F)
{
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    if (Outer.WorldInfo.NetMode == ENetMode.NM_Client)
    {
        Outer.DispatchCommand("ChangeSize" @ F);
        return;
    }
    if (SFXPawn_PlayerMP(Outer.Pawn) != None)
    {
        SFXPawn_PlayerMP(Outer.Pawn).SetSizeScale(F);
    }
    else if (SFXPlayerControllerMP(Outer) != None)
    {
        SFXPlayerControllerMP(Outer).MilanSizeScale = Class'SFXPawn_PlayerMP'.static.MilanClampSizeScale(F);
    }
}
// END MILAN CHANGE
