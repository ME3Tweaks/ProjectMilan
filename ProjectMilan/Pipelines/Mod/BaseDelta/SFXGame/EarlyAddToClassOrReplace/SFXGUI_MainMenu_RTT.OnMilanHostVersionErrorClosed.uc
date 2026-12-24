// MILAN CHANGE - 11/30/2026 - Mgamerz
// Kill game on any button press
public function OnMilanHostVersionErrorClosed(bool bAPressed, int nContext)
{
    oWorldInfo.ConsoleCommand("ReturnToLauncher");
}
