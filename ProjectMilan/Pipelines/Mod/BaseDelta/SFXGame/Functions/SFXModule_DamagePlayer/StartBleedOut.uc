public simulated function StartBleedOut()
{
    Super.StartBleedOut();
    // MILAN CHANGE - 12/15/2026 - Mgamerz
    // Screen and sound moved to StartBleedoutFX
    StartBleedoutFX();
    // END MILAN CHANGE
}
