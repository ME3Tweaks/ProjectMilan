// MILAN CHANGE - 12/04/2026 - Mgamerz
// Kill game on any button press
public function OnMilanHostVersionErrorClosed(bool bAPressed, int nContext)
{
    oWorldInfo.ConsoleCommand("ReturnToLauncher");
}
