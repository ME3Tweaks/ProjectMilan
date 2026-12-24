public function RemoveBlockingEndPoints()
{
    local SFXCustomReachSpec CustomReachSpec;
    local NavigationPoint EndNav;
    
    // MILAN CHANGE - 12/19/2026 - Mgamerz
    // Clear our BlockedBy before the cylinders go away
    CustomReachSpec = SFXCustomReachSpec(MovementPath);
    if (CustomReachSpec != None && CustomReachSpec.BlockedBy != None && (CustomReachSpec.BlockedBy == BlockingStartCylinder || CustomReachSpec.BlockedBy == BlockingEndCylinder))
    {
        CustomReachSpec.BlockedBy = None;
    }
    EndNav = NavigationPoint(MovementPath.End.Actor);
    if (EndNav != None)
    {
        CustomReachSpec = SFXCustomReachSpec(EndNav.GetReachSpecTo(MovementPath.Start));
        if (CustomReachSpec != None && CustomReachSpec.BlockedBy != None && (CustomReachSpec.BlockedBy == BlockingStartCylinder || CustomReachSpec.BlockedBy == BlockingEndCylinder))
        {
            CustomReachSpec.BlockedBy = None;
        }
    }
    // END MILAN CHANGE
    if (BlockingStartCylinder != None)
    {
        BlockingStartCylinder.Destroy();
        BlockingStartCylinder = None;
    }
    if (BlockingEndCylinder != None)
    {
        BlockingEndCylinder.Destroy();
        BlockingEndCylinder = None;
    }
    CustomReachSpec = SFXCustomReachSpec(MovementPath);
    if (CustomReachSpec != None)
    {
        CustomReachSpec.BlockingPawn = None;
    }
    EndNav = NavigationPoint(MovementPath.End.Actor);
    if (EndNav != None)
    {
        CustomReachSpec = SFXCustomReachSpec(EndNav.GetReachSpecTo(MovementPath.Start));
        if (CustomReachSpec != None)
        {
            CustomReachSpec.BlockingPawn = None;
        }
    }
}