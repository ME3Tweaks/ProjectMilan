public function BlockMoveEndPoints()
{
    local SFXCustomReachSpec CustomReachSpec;
    local NavigationPoint EndNav;
    
    BlockingStartCylinder = m_oPawn.Spawn(Class'SFXReachSpecPlaceholderCylinder', , , MovementPath.Start.location);
    if (BlockingStartCylinder != None)
    {
        BlockingStartCylinder.PawnsToIgnore[0] = m_oPawn;
        BlockingStartCylinder.SetCollisionSize(m_oPawn.GetCollisionRadius() * 1.14999998, m_oPawn.GetCollisionHeight());
    }
    BlockingEndCylinder = m_oPawn.Spawn(Class'SFXReachSpecPlaceholderCylinder', , , MovementPath.End.Actor.location);
    if (BlockingEndCylinder != None)
    {
        BlockingEndCylinder.PawnsToIgnore[0] = m_oPawn;
        BlockingEndCylinder.SetCollisionSize(m_oPawn.GetCollisionRadius() * 1.14999998, m_oPawn.GetCollisionHeight());
    }
    CustomReachSpec = SFXCustomReachSpec(MovementPath);
    if (CustomReachSpec != None)
    {
        CustomReachSpec.BlockingPawn = m_oPawn;
        // MILAN CHANGE - 12/19/2026 - Mgamerz
        // Pathing system ignores BlockingPawn, so we set the cylinder here to make pawns avoid this route that aren't using it
        if (CustomReachSpec.BlockedBy == None)
        {
            CustomReachSpec.BlockedBy = BlockingStartCylinder;
        }
        // END MILAN CHANGE
    }
    EndNav = NavigationPoint(MovementPath.End.Actor);
    if (EndNav != None)
    {
        CustomReachSpec = SFXCustomReachSpec(EndNav.GetReachSpecTo(MovementPath.Start));
        if (CustomReachSpec != None)
        {
            CustomReachSpec.BlockingPawn = m_oPawn;
            // MILAN CHANGE - 12/19/2026 - Mgamerz
            if (CustomReachSpec.BlockedBy == None)
            {
                CustomReachSpec.BlockedBy = BlockingEndCylinder;
            }
            // END MILAN CHANGE
        }
    }
}