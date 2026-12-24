// MILAN CHANGE - Mgamerz - 2026/11/21
// OmniKey-Split - Callback for storm when sliding over cover to turn it back on
// Stumpy - 2026/12/07 - Also check for Shared_Action so controller can also check this
public final function ResumeStormIfSprintHeld()
{
    if (BioPlayerInput(Outer.PlayerInput).IsAliasKeyHeld("PC_Sprint") || BioPlayerInput(Outer.PlayerInput).IsAliasKeyHeld("Shared_Action"))
    {
        StormOn();
    }
}