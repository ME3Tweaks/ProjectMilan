// MILAN CHANGE - 11/29/2026 - Mgamerz
// No longer final, so SFXGUI_Credits_Milan can add our credits first
public function InitializeCredits()
{
    local float fFlashingCreditTime;

    fFlashingCreditTime = InitializeFlashingCredits();
    if (ScrollingCreditStartTime > 0.0 && ScrollingCreditStartTime < fFlashingCreditTime)
    {
        LogInternal("WARNING: Credits: Flashing credits will end at " $ fFlashingCreditTime $ " seconds. Scrolling Credits should have started at " $ ScrollingCreditStartTime $ " seconds.", );
    }
    InitializeScrollingCredits();
}
