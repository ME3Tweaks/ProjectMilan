// MILAN CHANGE - Mgamerz - 12/15/2026
// MaxAngleChange now scales by frame time so it matches 60FPS
public simulated function TickNPC(float DeltaTime)
{
    local Vector DesiredOrientation;
    local Vector CurrentOrientation;
    local float fAngle;
    local float fSpeedRatio;
    local float fAngleChange;
    // MILAN CHANGE - Mgamerz - 12/15/2026
    local float fFrameScale;
    // END MILAN CHANGE

    TimeAlive += DeltaTime;
    SetSpeed(DeltaTime);
    if (AcquiredTarget == None)
    {
        AcquireTarget();
    }
    if (AcquiredTarget != None)
    {
        if (!LostTarget)
        {
            MyLastTargetLocation = GetAimLocation();
            if (VSize(GetAimLocation() - location) < EvadeDistance)
            {
                if (SFXPawn_Player(AcquiredTarget) != None && (AcquiredTarget.CurrentCustomAction == 54 || AcquiredTarget.CurrentCustomAction == 55 || AcquiredTarget.CurrentCustomAction == 56 || AcquiredTarget.CurrentCustomAction == 57))
                {
                    LostTarget = TRUE;
                }
            }
        }
        DesiredOrientation = Normal(MyLastTargetLocation - location);
        CurrentOrientation = Normal(Vector(Rotation));
        fAngle = GetAngleBetween(DesiredOrientation, CurrentOrientation);
        if (fAngle > float(0))
        {
            // MILAN CHANGE - Scale by frame time
            fFrameScale = FClamp(DeltaTime, 0.0, 0.1) * 60.0;
            fSpeedRatio = FClamp(VSize(AcquiredTarget.Velocity) / FMax(0.100000001, AcquiredTarget.GetMaxSpeed()), 0.0, 0.5);
            fAngleChange = MaxAngleChange * (1.0 + fSpeedRatio) * fFrameScale;
            if (fAngle > fAngleChange)
            {
                CurrentOrientation = VLerp(CurrentOrientation, DesiredOrientation, fAngleChange / fAngle);
                SetRotation(Rotator(CurrentOrientation));
            }
            // END MILAN CHANGE
            else
            {
                SetRotation(Rotator(DesiredOrientation));
            }
            Velocity = Normal(Vector(Rotation)) * Speed;
        }
    }
    else
    {
        DefaultUpdateVelocity();
    }
}
