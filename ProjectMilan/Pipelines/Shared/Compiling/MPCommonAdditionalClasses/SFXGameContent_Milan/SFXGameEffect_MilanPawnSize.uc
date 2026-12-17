// NEW to Milan - 12/14/2026 - Mgamerz
// Game effect applied when using changesize
Class SFXGameEffect_MilanPawnSize extends SFXGameEffect_MovementSpeedBonus;

public function OnApplied()
{
    local SFXPawn_PlayerMP PlayerPawn;
    
    PlayerPawn = SFXPawn_PlayerMP(Owner);
    if (PlayerPawn != None)
    {
        ApplyPawnScale(PlayerPawn, PlayerPawn.SizeScale);
    }
    Super.OnApplied();
}
public function OnRemoved()
{
    local SFXPawn_PlayerMP PlayerPawn;
    
    Super.OnRemoved();
    PlayerPawn = SFXPawn_PlayerMP(Owner);
    if (PlayerPawn != None)
    {
        ApplyPawnScale(PlayerPawn, 1.0);
    }
}
public static final function ApplyPawnScale(SFXPawn_PlayerMP PlayerPawn, float Scale)
{
    local SFXCharacterClass PlayerClass;
    
    PlayerPawn.CylinderComponent.SetCylinderSize(PlayerPawn.default.CylinderComponent.CollisionRadius * Scale, PlayerPawn.default.CylinderComponent.CollisionHeight * Scale);
    PlayerPawn.SetDrawScale(Scale);
    PlayerClass = PlayerPawn.PlayerClass;
    if (PlayerClass != None)
    {
        PlayerPawn.CameraHookScale = PlayerClass.CameraHookScale * Scale;
        PlayerPawn.CameraHookOffset = PlayerClass.CameraHookOffset * Scale;
        PlayerPawn.CameraArmScale = PlayerClass.CameraArmScale * Scale;
        PlayerPawn.CameraArmOffset = PlayerClass.CameraArmOffset * Scale;
    }
    else
    {
        PlayerPawn.CameraHookScale = Scale;
        PlayerPawn.CameraHookOffset = vect(0.0, 0.0, 0.0);
        PlayerPawn.CameraArmScale = Scale;
        PlayerPawn.CameraArmOffset = vect(0.0, 0.0, 0.0);
    }
    if (PlayerPawn.Role == ENetRole.ROLE_Authority || PlayerPawn.IsLocallyControlled())
    {
        PlayerPawn.SetLocation(PlayerPawn.Location);
    }
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}
